using System.Net.Http.Headers;
using System.Text;

namespace Tempus.Web.Tests.Perf;

public static class Helpers
{
    public static HttpClient GetCapableClient()
    {
        // Reuse a single HttpClient instance across your app
        // Each client gets its own handler (= own connection pool); allow several
        // parallel HTTP/2 connections instead of multiplexing everything over one.
        var handler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true,
            MaxConnectionsPerServer = int.MaxValue,
        };
        HttpClient client = new(handler);
        client.BaseAddress = new Uri("https://g02.ina3a.gbssg.ch");
        
        // 1. Format as "username:password" and encode to Base64
        var byteArray = "ina3a-g02:b4b608f24c87bc5ed736b12f6006a9c784c4"u8.ToArray();
        var base64Credentials = Convert.ToBase64String(byteArray);

        // 2. Attach to the Authorization header
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Credentials);

        return client;
    }
}