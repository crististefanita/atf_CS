using System.Text.Json;
using Atf.Selenium;

namespace Atf.Selenium.Checks;

public sealed class SeleniumTrafficTests
{
    [Test]
    public async Task BrowserLogsRetainOriginalResponseWithoutIssuingASecondRequest()
    {
        var commands = new List<string>();
        var logs = new List<string>();
        var traffic = new SeleniumTraffic(new Uri("https://example.invalid"), (method, arguments) =>
        {
            commands.Add(method);
            if (method == "Network.enable")
            {
                Assert.That(arguments["enableDurableMessages"], Is.EqualTo(true));
                return new Dictionary<string, object>();
            }
            Assert.That(method, Is.EqualTo("Network.getResponseBody"));
            Assert.That(arguments["requestId"], Is.EqualTo("original"));
            return new Dictionary<string, object> { ["body"] = "{\"id\":42,\"token\":\"secret\"}", ["base64Encoded"] = false };
        }, () =>
        {
            var admitted = logs.ToArray();
            logs.Clear();
            return admitted;
        });
        var marker = await traffic.MarkerAsync();
        logs.Add(Log("Network.requestWillBeSent", new
        {
            requestId = "original",
            timestamp = 1,
            request = new { method = "POST", url = "https://example.invalid/orders", postData = "{\"quantity\":2}" }
        }));
        logs.Add(Log("Network.responseReceived", new
        {
            requestId = "original",
            response = new { status = 201, mimeType = "application/json" }
        }));
        logs.Add(Log("Network.loadingFinished", new { requestId = "original", timestamp = 2 }));

        var exchange = (await traffic.SinceAsync(marker)).Single();
        Assert.That(exchange.Status, Is.EqualTo(201));
        Assert.That(exchange.Url.AbsolutePath, Is.EqualTo("/orders"));
        Assert.That(exchange.RequestJson, Is.EqualTo("{\"quantity\":2}"));
        Assert.That(exchange.ResponseJson, Is.EqualTo("{\"id\":42,\"token\":\"[redacted]\"}"));
        Assert.That(commands, Is.EqualTo(new[] { "Network.enable", "Network.getResponseBody" }));
    }

    private static string Log(string method, object parameters) =>
        JsonSerializer.Serialize(new { message = new { method, @params = parameters } });
}
