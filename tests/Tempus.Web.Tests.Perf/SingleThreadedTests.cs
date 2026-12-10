using System.Net.Http.Headers;
using System.Text;

namespace Tempus.Web.Tests.Perf;

using System.Net.Http;
using System.Net.Http.Json;

[Collection("Perf")]
public class SingleThreadedTests
{
    [PerfFact]
    public async Task Handles_n_Requests_Timely_Same_Client()
    {
        var client = Helpers.GetCapableClient();
        client.Timeout = TimeSpan.FromSeconds(5);
        var count = 1000;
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