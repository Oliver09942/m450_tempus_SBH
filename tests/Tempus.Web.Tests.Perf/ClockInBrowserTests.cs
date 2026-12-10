using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace Tempus.Web.Tests.Perf;

/// <summary>
/// One headless Chrome process, 25 isolated browser contexts (own cookies/storage, like separate
/// incognito profiles). Far lighter on RAM than 25 browser instances.
/// </summary>
[Collection("Perf")]
public class ClockInBrowserTests
{
    private const int Sessions = 25;
    private const double MaxRequestMs = 2500;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private readonly ITestOutputHelper _output;
    public ClockInBrowserTests(ITestOutputHelper output) => _output = output;

    private sealed record Session(string Login, string Handle);

    [PerfFact]
    public void TwentyFive_Isolated_Sessions_Start_Timer_Concurrently()
    {
        var details = TestDetails.Load();
        // Employees only: they have a personal timer. Distinct accounts so sessions don't interfere.
        var logins = details.Accounts.Where(a => a.Role == "Mitarbeit").Take(Sessions).Select(a => a.Login).ToList();
        Assert.Equal(Sessions, logins.Count);

        var options = new ChromeOptions();
        options.AddArguments("--headless=new", "--disable-gpu", "--no-sandbox", "--window-size=1400,1000");
        using var driver = new ChromeDriver(options); // Selenium Manager fetches driver (and Chrome if missing)
        var wait = new WebDriverWait(driver, Timeout);
        var failures = new List<string>();

        var browserWs = GetBrowserWebSocketUrl(driver);

        // 1. Isolated context + tab per account, logged in.
        var sessions = new List<Session>();
        foreach (var login in logins)
        {
            try
            {
                var s = OpenIsolatedSession(driver, browserWs, details, login);
                sessions.Add(s);
                LogIn(driver, wait, details, login);
                EnsureTimerStopped(driver, wait);
            }
            catch (Exception ex)
            {
                failures.Add($"{login}: setup failed: {ex.GetType().Name}: {ex.Message}");
                sessions.RemoveAll(x => x.Login == login);
                if (sessions.Count == 0 && failures.Count >= 2) break; // failed to set up a session, abort test 
            }
        }

        Assert.True(sessions.Count > 0, string.Join(Environment.NewLine, failures));

        // 2. Fire all clock-ins at the same instant
        try { FireSimultaneously(browserWs, sessions); }
        catch (Exception ex) { failures.Add($"burst failed: {ex.GetType().Name}: {ex.Message}"); }

        // 3. Everyone must show a running timer, and every request must have been fast enough.
        sessions = ForEach(driver, sessions, failures, "timer running", () =>
            wait.Until(d => d.FindElements(By.CssSelector(".pill")).Any(p => p.Text == "Läuft")));
        ForEach(driver, sessions, failures, "request time", () => { }, s => AssertRequestsFastEnough(driver, s.Login, failures));

        // 4. Cleanup so the test is repeatable.
        ForEach(driver, sessions, failures, "cleanup", () => EnsureTimerStopped(driver, wait));

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    /// <summary>
    /// Attaches to every tab over one browser-level CDP connection and sends all commands up front.
    /// Each tab opens the "Einstempeln" dialog and then submits it at one shared wall-clock instant
    /// (setTimeout until <c>fireAt</c>), so the 25 requests start within a millisecond or two.
    /// </summary>
    private static void FireSimultaneously(string wsUrl, List<Session> sessions)
    {
        using var ws = new ClientWebSocket();
        using var cts = new CancellationTokenSource(Timeout);
        ws.ConnectAsync(new Uri(wsUrl), cts.Token).GetAwaiter().GetResult();

        var nextId = 0;
        void Send(int id, string method, object parameters, string? sessionId = null)
        {
            var msg = sessionId is null
                ? JsonSerializer.SerializeToUtf8Bytes(new { id, method, @params = parameters })
                : JsonSerializer.SerializeToUtf8Bytes(new { id, method, @params = parameters, sessionId });
            ws.SendAsync(msg, WebSocketMessageType.Text, true, cts.Token).GetAwaiter().GetResult();
        }

        // Collects the responses for the given ids (events and other replies are skipped).
        Dictionary<int, JsonElement> Receive(ICollection<int> ids)
        {
            var results = new Dictionary<int, JsonElement>();
            var buffer = new byte[64 * 1024];
            while (results.Count < ids.Count)
            {
                using var ms = new MemoryStream();
                WebSocketReceiveResult r;
                do
                {
                    r = ws.ReceiveAsync(buffer, cts.Token).GetAwaiter().GetResult();
                    ms.Write(buffer, 0, r.Count);
                } while (!r.EndOfMessage);

                var doc = JsonDocument.Parse(ms.ToArray()).RootElement.Clone();
                if (doc.TryGetProperty("id", out var rid) && ids.Contains(rid.GetInt32()))
                    results[rid.GetInt32()] = doc;
            }
            return results;
        }

        // Attach (flatten = one connection, per-tab sessionId).
        var attachIds = sessions.ToDictionary(x => x.Handle, _ => ++nextId);
        foreach (var x in sessions)
            Send(attachIds[x.Handle], "Target.attachToTarget", new { targetId = x.Handle, flatten = true });
        var attached = Receive(attachIds.Values);
        var cdpSessions = sessions.ToDictionary(x => x.Login, x =>
        {
            var reply = attached[attachIds[x.Handle]];
            if (reply.TryGetProperty("error", out var err)) throw new InvalidOperationException($"{x.Login}: attach: {err}");
            return reply.GetProperty("result").GetProperty("sessionId").GetString()!;
        });

        // Send everything first, with a shared fire time far enough ahead to cover the send loop.
        var fireAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + 2000;
        var script = $$"""
            (async () => {
                document.querySelector("button[data-action='start']").click();
                await new Promise(r => setTimeout(r, {{fireAt}} - Date.now()));
                document.querySelector('#submit').click();
                return Date.now();
            })()
            """;
        var evalIds = new Dictionary<string, int>();
        foreach (var x in sessions)
        {
            evalIds[x.Login] = ++nextId;
            Send(evalIds[x.Login], "Runtime.evaluate",
                new { expression = script, awaitPromise = true, returnByValue = true }, cdpSessions[x.Login]);
        }

        var replies = Receive(evalIds.Values);
        var errors = sessions
            .Select(x => (x.Login, Reply: replies[evalIds[x.Login]]))
            .Where(t => t.Reply.TryGetProperty("error", out _) || t.Reply.GetProperty("result").TryGetProperty("exceptionDetails", out _))
            .Select(t => $"{t.Login}: {t.Reply.GetRawText()}")
            .ToList();
        if (errors.Count > 0) throw new InvalidOperationException(string.Join("; ", errors));
    }

    /// <summary>Runs the action in each session's tab; sessions that throw are reported and dropped.</summary>
    private static List<Session> ForEach(IWebDriver driver, List<Session> sessions, List<string> failures, string step,
        Action action, Action<Session>? withSession = null)
    {
        var ok = new List<Session>();
        foreach (var s in sessions)
        {
            try
            {
                driver.SwitchTo().Window(s.Handle);
                action();
                withSession?.Invoke(s);
                ok.Add(s);
            }
            catch (Exception ex)
            {
                failures.Add($"{s.Login}: {step} failed: {ex.GetType().Name}: {ex.Message}");
            }
        }
        return ok;
    }

    /// <summary>
    /// Creates a fresh CDP browser context (separate cookie jar, storage and cache) with one tab,
    /// and makes the driver switch to it. chromedriver window handles are CDP target ids.
    /// Target.* commands are browser-level, so they go over Chrome's browser websocket, not the page session.
    /// </summary>
    private static Session OpenIsolatedSession(ChromeDriver driver, string browserWs, TestDetails details, string login)
    {
        var ctx = BrowserCdp(browserWs, "Target.createBrowserContext", new { disposeOnDetach = false });
        var contextId = ctx.GetProperty("browserContextId").GetString()!;
        var target = BrowserCdp(browserWs, "Target.createTarget", new { url = "about:blank", browserContextId = contextId });
        var handle = target.GetProperty("targetId").GetString()!;
        driver.SwitchTo().Window(handle);

        // The site sits behind HTTP Basic auth ("entrance"); send it on every request of this tab.
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{details.EntranceUser}:{details.EntrancePassword}"));
        driver.ExecuteCdpCommand("Network.enable", new Dictionary<string, object?>());
        driver.ExecuteCdpCommand("Network.setExtraHTTPHeaders", new Dictionary<string, object?>
        {
            ["headers"] = new Dictionary<string, object?> { ["Authorization"] = $"Basic {token}" },
        });
        return new Session(login, handle);
    }

    private static string GetBrowserWebSocketUrl(ChromeDriver driver)
    {
        var chromeOptions = (Dictionary<string, object>)driver.Capabilities.GetCapability("goog:chromeOptions");
        var address = (string)chromeOptions["debuggerAddress"]; // host:port
        using var http = new HttpClient();
        var json = http.GetStringAsync($"http://{address}/json/version").GetAwaiter().GetResult();
        return JsonDocument.Parse(json).RootElement.GetProperty("webSocketDebuggerUrl").GetString()!;
    }

    private static int _cdpId;

    /// <summary>One-shot browser-level CDP call over Chrome's DevTools websocket.</summary>
    private static JsonElement BrowserCdp(string wsUrl, string method, object parameters)
    {
        using var ws = new ClientWebSocket();
        using var cts = new CancellationTokenSource(Timeout);
        ws.ConnectAsync(new Uri(wsUrl), cts.Token).GetAwaiter().GetResult();

        var id = Interlocked.Increment(ref _cdpId);
        var payload = JsonSerializer.SerializeToUtf8Bytes(new { id, method, @params = parameters });
        ws.SendAsync(payload, WebSocketMessageType.Text, true, cts.Token).GetAwaiter().GetResult();

        var buffer = new byte[64 * 1024];
        while (true)
        {
            using var ms = new MemoryStream();
            WebSocketReceiveResult r;
            do
            {
                r = ws.ReceiveAsync(buffer, cts.Token).GetAwaiter().GetResult();
                ms.Write(buffer, 0, r.Count);
            } while (!r.EndOfMessage);

            var doc = JsonDocument.Parse(ms.ToArray()).RootElement;
            if (!doc.TryGetProperty("id", out var rid) || rid.GetInt32() != id) continue; // skip events
            if (doc.TryGetProperty("error", out var err))
                throw new InvalidOperationException($"{method}: {err}");
            return doc.GetProperty("result").Clone();
        }
    }

    private static void LogIn(IWebDriver driver, WebDriverWait wait, TestDetails details, string login)
    {
        driver.Navigate().GoToUrl(details.BaseUrl);
        wait.Until(d => d.FindElements(By.Name("login")).Count > 0);
        driver.FindElement(By.Name("login")).SendKeys(login);
        driver.FindElement(By.Name("password")).SendKeys(details.AppPassword);
        driver.FindElement(By.CssSelector("#loginform button.primary")).Click();
        wait.Until(d => d.FindElements(By.CssSelector("button[data-action='start'], button[data-action='stop']")).Count > 0);
    }

    /// <summary>If a timer is already running (e.g. from a previous run), discard it.</summary>
    private static void EnsureTimerStopped(IWebDriver driver, WebDriverWait wait)
    {
        var cancel = driver.FindElements(By.CssSelector("button[data-action='cancelTimer']"));
        if (cancel.Count == 0) return;
        cancel[0].Click();
        wait.Until(d => d.FindElement(By.Id("dialog")).Displayed);
        driver.FindElement(By.Id("submit")).Click();
        wait.Until(d => d.FindElements(By.CssSelector("button[data-action='start']")).Count > 0);
    }

    /// <summary>
    /// Every request the page made (document, scripts, fetch/XHR) must have completed within
    /// <see cref="MaxRequestMs"/>, measured by the browser's Navigation/Resource Timing.
    /// </summary>
    private void AssertRequestsFastEnough(IWebDriver driver, string login, List<string> failures)
    {
        var entries = (IEnumerable<object>)((IJavaScriptExecutor)driver).ExecuteScript(
            """
            return [...performance.getEntriesByType('navigation'), ...performance.getEntriesByType('resource')]
                .map(e => [e.name, e.duration]);
            """);

        var slowest = 0.0;
        foreach (IReadOnlyCollection<object> e in entries)
        {
            var url = e.ElementAt(0).ToString();
            var ms = Convert.ToDouble(e.ElementAt(1));
            slowest = Math.Max(slowest, ms);
            if (ms > MaxRequestMs)
                failures.Add($"{login}: request took {ms:F0} ms (limit {MaxRequestMs:F0} ms): {url}");
        }
        _output.WriteLine($"{login}: slowest request {slowest:F0} ms (limit {MaxRequestMs:F0} ms)");
    }
}
