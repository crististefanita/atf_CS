using System.Text.Json;
using Atf.Api;
using Atf.Playwright;
using Microsoft.Playwright;

namespace Atf.Playwright.Checks;

public sealed class PlaywrightTrafficTests
{
    [Test]
    public async Task NamedProtocolEventsReachTheOwnedJournalAndReleaseTheConnection()
    {
        var session = new ProtocolProbe();
        var journal = new TrafficJournal(new Uri("https://example.invalid"), 4);
        var traffic = await PlaywrightTraffic.StartAsync(session, journal, TimeSpan.FromSeconds(1));
        session.Raise("Network.requestWillBeSent", new
        {
            requestId = "original",
            timestamp = 1,
            request = new { method = "POST", url = "https://example.invalid/orders", postData = "{}" }
        });
        session.Raise("Network.responseReceived", new
        {
            requestId = "original",
            response = new { status = 200, mimeType = "application/json" }
        });
        session.Raise("Network.loadingFinished", new { requestId = "original", timestamp = 2 });
        Assert.That(session.Calls, Is.EqualTo(new[] { "Network.enable", "Network.getResponseBody" }),
            "Read the completed original body before the next browser observation.");
        session.OriginalBodyReadable = false;
        await traffic.FlushAsync();
        await traffic.DetachAsync();

        var row = journal.Since(0).Single();
        Assert.That(row.ResponseJson, Is.EqualTo("{\"id\":12}"));
        Assert.That(row.Url.AbsolutePath, Is.EqualTo("/orders"));
        Assert.That(session.Calls, Is.EqualTo(new[] { "Network.enable", "Network.getResponseBody", "detach" }));
    }

    [Test]
    public async Task OriginalBodyStillUnavailableAfterBothReadsRemainsFailedEvidence()
    {
        var session = new ProtocolProbe { OriginalBodyReadable = false };
        var journal = new TrafficJournal(new Uri("https://example.invalid"), 4);
        var traffic = await PlaywrightTraffic.StartAsync(session, journal, TimeSpan.FromSeconds(1));
        session.Raise("Network.requestWillBeSent", new
        {
            requestId = "original",
            timestamp = 1,
            request = new { method = "POST", url = "https://example.invalid/users/register", postData = "{}" }
        });
        session.Raise("Network.responseReceived", new
        {
            requestId = "original",
            response = new { status = 201, mimeType = "application/json" }
        });
        session.Raise("Network.loadingFinished", new { requestId = "original", timestamp = 2 });
        Assert.That(journal.Since(0), Is.Empty);
        await traffic.FlushAsync();
        await traffic.FlushAsync();
        await traffic.DetachAsync();

        var row = journal.Since(0).Single();
        Assert.That(row.Status, Is.EqualTo(201));
        Assert.That(row.ResponseCaptured, Is.False);
        Assert.That(row.ResponseJson, Does.Contain("original-response-not-readable"));
        Assert.That(session.Calls, Is.EqualTo(new[] { "Network.enable", "Network.getResponseBody", "Network.getResponseBody", "detach" }));
    }

    [Test]
    public void FailedProtocolActivationDetachesTheAcquiredSession()
    {
        var session = new ProtocolProbe { ActivationFailure = new InvalidOperationException("protocol activation failed") };
        var journal = new TrafficJournal(new Uri("https://example.invalid"), 4);
        var observed = Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await PlaywrightTraffic.StartAsync(session, journal, TimeSpan.FromSeconds(1)));
        Assert.That(observed, Is.SameAs(session.ActivationFailure));
        Assert.That(session.Calls, Is.EqualTo(new[] { "Network.enable", "detach" }));
    }

    private sealed class ProtocolProbe : ICDPSession
    {
        private readonly Dictionary<string, EventProbe> events = new(StringComparer.Ordinal);
        public List<string> Calls { get; } = [];
        public Exception? ActivationFailure { get; init; }
        public bool OriginalBodyReadable { get; set; } = true;
        public event EventHandler<ICDPSession> Close = delegate { };

        public Task<JsonElement?> SendAsync(string method, Dictionary<string, object>? args = null,
            CDPSessionSendOptions? options = null)
        {
            Calls.Add(method);
            if (method == "Network.enable")
            {
                Assert.That(args?["enableDurableMessages"], Is.EqualTo(true));
                return ActivationFailure is null ? Task.FromResult<JsonElement?>(null)
                    : Task.FromException<JsonElement?>(ActivationFailure);
            }
            Assert.That(method, Is.EqualTo("Network.getResponseBody"));
            Assert.That(args?["requestId"], Is.EqualTo("original"));
            if (!OriginalBodyReadable) return Task.FromException<JsonElement?>(new InvalidOperationException("Stored response was unavailable."));
            return Task.FromResult<JsonElement?>(JsonSerializer.SerializeToElement(new
            {
                body = "{\"id\":12}",
                base64Encoded = false
            }));
        }

        public ICDPSessionEvent Event(string eventName)
        {
            if (!events.TryGetValue(eventName, out var item))
            {
                item = new EventProbe(eventName);
                events.Add(eventName, item);
            }
            return item;
        }

        public Task DetachAsync()
        {
            Calls.Add("detach");
            Close(this, this);
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync() => new(DetachAsync());

        public void Raise(string name, object parameters) => events[name].Raise(JsonSerializer.SerializeToElement(parameters));
    }

    private sealed class EventProbe(string name) : ICDPSessionEvent
    {
        public string EventName { get; } = name;
        public event EventHandler<JsonElement?> OnEvent = delegate { };
        public void Raise(JsonElement parameters) => OnEvent(this, parameters);
    }
}
