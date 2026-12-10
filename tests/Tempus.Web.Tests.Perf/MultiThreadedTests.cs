namespace Tempus.Web.Tests.Perf;

[Collection("Perf")] // same collection as SingleThreadedTests -> they never run at the same time
public class MultiThreadedTests
{
    [PerfFact]
    public async Task Handles_n_Requests_Timely_Multithreaded()
    {
        const int workers = 10;

        ThreadPool.SetMinThreads(Math.Max(64, workers * 2), 64);

        var start = new TaskCompletionSource();
        var tasks = Enumerable.Range(0, workers)
            .Select(_ => Task.Run(async () =>
            {
                await start.Task;
                await InitiateRequests();
            }))
            .ToArray();

        await Task.Delay(200); // ensure start barrier is reached
        start.SetResult();
        await Task.WhenAll(tasks);
    }

    private async Task InitiateRequests()
    {
        var client = Helpers.GetCapableClient();
        client.Timeout = TimeSpan.FromSeconds(5);
        var count = 10;
        Task<HttpResponseMessage>[] tasks = new Task<HttpResponseMessage>[count];
        for (int i = 0; i < count; i++)
        {
            var responseTask = client.GetAsync("");
            tasks[i] = responseTask;
        }

        await Task.WhenAll(tasks);

        string? defaultContent = null;
        for (var i = 0; i < count; i++)
        {
            var response = await tasks[i];
            var content = await response.Content.ReadAsStringAsync();
            if (defaultContent == null) defaultContent = content;
            else
            {
                Assert.Equal(defaultContent[..50], content[..50]);
            }
            response.EnsureSuccessStatusCode();
        }
    }
}