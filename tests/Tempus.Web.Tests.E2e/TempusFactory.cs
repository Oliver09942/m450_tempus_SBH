using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace Tempus.Web.Tests.E2e;

/// <summary>Seeded demo database, created once per test run and copied for every factory.</summary>
static class TemplateDatabase
{
    static readonly Lazy<string> path = new(() =>
    {
        var dir = Path.Combine(Path.GetTempPath(), "tempus-e2e-template-" + Guid.NewGuid().ToString("N"));
        new Datenbank(dir).Init(); // seeds 50 people, 3 projects and entries from last month until today
        SqliteConnection.ClearAllPools(); // flush the WAL into the main file before copying
        return Path.Combine(dir, "tempus.sqlite3");
    });

    public static string DbPath => path.Value;
}

/// <summary>
/// Hosts Tempus.Web in memory on its own copy of the seeded demo database.
/// The app only accepts the Host header 127.0.0.1 and requires "X-Tempus: 1" on writes; clients handle both.
/// </summary>
public class TempusFactory : WebApplicationFactory<Program>
{
    public string DataDir { get; } = Path.Combine(Path.GetTempPath(), "tempus-e2e-" + Guid.NewGuid().ToString("N"));
    public string DbFile => Path.Combine(DataDir, "tempus.sqlite3");

    public TempusFactory() : this(null) { }

    /// <param name="arrange">Optional SQL setup that runs before the app starts.</param>
    public TempusFactory(Action<SqliteConnection>? arrange)
    {
        Directory.CreateDirectory(DataDir);
        File.Copy(TemplateDatabase.DbPath, DbFile);
        if (arrange != null)
        {
            using var db = Open();
            arrange(db);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("DataDir", DataDir);
        builder.UseSetting("NoBrowser", "true");
    }

    /// <summary>Direct database access for arranging and verifying state.</summary>
    public SqliteConnection Open()
    {
        var db = new SqliteConnection($"Data Source={DbFile};Foreign Keys=True");
        db.Open();
        return db;
    }

    public int PersonId(string login)
    {
        using var db = Open();
        return db.ExecuteScalar<int>("select id from people where login=@login", new { login });
    }

    /// <summary>A client without a session. Handles cookies, uses Host 127.0.0.1 and sends the write header.</summary>
    public HttpClient CreateAnonymousClient(bool writeHeader = true)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://127.0.0.1"),
            HandleCookies = true,
            AllowAutoRedirect = false,
        });
        if (writeHeader) client.DefaultRequestHeaders.Add("X-Tempus", "1");
        return client;
    }

    public async Task<HttpClient> LoginAsync(string login, string password = RoleMatrix.Password)
    {
        var client = CreateAnonymousClient();
        var response = await client.PostAsJsonAsync("/api/login", new { login, password });
        Assert.True(response.StatusCode == System.Net.HttpStatusCode.NoContent, $"Login of '{login}' failed: {(int)response.StatusCode}");
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(DataDir, true); } catch (IOException) { }
    }
}

/// <summary>Shared read-only instance for xUnit class fixtures. Tests using it must not modify data.</summary>
public sealed class ReadOnlyTempusFactory : TempusFactory;
