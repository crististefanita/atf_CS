using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Atf.Api;
using Atf.Core;

namespace Atf.Api.Checks;

public sealed class ApiEvidenceTests
{
    private static readonly Uri Origin = new("https://service.example.invalid");

    [Test]
    public void CaptureRedactsPrivateFieldsAndKeepsBusinessFacts()
    {
        var sanitized = JsonEvidence.Sanitized("""
            { "billing_address": "private-address", "shipping": { "phone": "private-phone" },
              "items": [{ "sku": "P-42", "quantity": 2, "clientSecret": "private-token" }],
              "refreshToken": null, "billing-email": "" }
            """);
        var evidence = JsonNode.Parse(sanitized)!;
        Assert.That(evidence["billing_address"]!.GetValue<string>(), Is.EqualTo("[redacted]"));
        Assert.That(evidence["shipping"]!["phone"]!.GetValue<string>(), Is.EqualTo("[redacted]"));
        Assert.That(evidence["items"]![0]!["sku"]!.GetValue<string>(), Is.EqualTo("P-42"));
        Assert.That(evidence["items"]![0]!["quantity"]!.GetValue<int>(), Is.EqualTo(2));
        Assert.That(evidence["items"]![0]!["clientSecret"]!.GetValue<string>(), Is.EqualTo("[redacted]"));
        Assert.That(evidence["refreshToken"]!.GetValue<string>(), Is.EqualTo("[absent]"));
        Assert.That(evidence["billing-email"]!.GetValue<string>(), Is.EqualTo("[absent]"));
        Assert.That(sanitized, Does.Not.Contain("private-"));
    }

    [TestCase("{\"id\":1,\"id\":2}")]
    [TestCase("[{\"id\":1,\"\\u0069d\":2}]")]
    [TestCase("{\"id\":1} []")]
    public void AmbiguousEvidenceIsUnavailableWithoutItsRawBody(string input)
    {
        Assert.That(() => JsonEvidence.Read(input), Throws.ArgumentException);
        Assert.That(JsonEvidence.Sanitized(input), Is.EqualTo("{\"capture\":\"unavailable\",\"reason\":\"invalid-or-oversized-json\"}"));
    }

    [Test]
    public void CaptureBoundsUtf8BytesAsWellAsNesting()
    {
        string oversized = "\"" + new string('ă', JsonEvidence.MaximumBytes / 2) + "\"";
        string deep = new string('[', 65) + "0" + new string(']', 65);
        foreach (var input in new[] { oversized, deep }) Assert.That(() => JsonEvidence.Read(input), Throws.ArgumentException);
    }

    [Test]
    public void JournalScopesOriginAndRedactsPrivateQueryValuesBeforeSettlement()
    {
        var journal = new TrafficJournal(Origin, 2);
        Assert.That(journal.Request("GET", "http://service.example.invalid/orders", null), Is.Null);
        Assert.That(journal.Request("GET", "https://other.example.invalid/orders", null), Is.Null);
        Assert.That(journal.Request("OPTIONS", "https://service.example.invalid/orders", null), Is.Null);
        Assert.That(journal.Request("GET", "https://user:token@service.example.invalid/orders", null), Is.Null);
        var pending = journal.Request("post", "https://service.example.invalid:443/orders?%65mail=secret%40example.invalid&quantity=2",
            "{\"password\":\"private-password\",\"quantity\":2}");
        journal.Complete(pending, 201, "{\"token\":\"private-token\",\"id\":42}", "application/json", 100);

        var row = journal.Since(0).Single();
        Assert.That(row.Url.Query, Is.EqualTo("?%65mail=%5Bredacted%5D&quantity=2").Or.EqualTo("?email=%5Bredacted%5D&quantity=2"));
        Assert.That(row.Method, Is.EqualTo("POST"));
        Assert.That(row.ResponseJson, Is.EqualTo("{\"token\":\"[redacted]\",\"id\":42}"));
        Assert.That(row.RequestJson, Is.EqualTo("{\"password\":\"[redacted]\",\"quantity\":2}"));
        Assert.That(row.ElapsedNanos, Is.EqualTo(100));
        Assert.That(journal.Since(journal.Marker()), Is.Empty);
    }

    [Test]
    public void TerminalAndForeignTokensCannotOverwriteOriginalObservations()
    {
        var journal = new TrafficJournal(Origin, 1);
        var other = new TrafficJournal(Origin, 1);
        var first = journal.Request("GET", "https://service.example.invalid/orders", null);
        Assert.That(() => other.Complete(first, 200, "{}"), Throws.InvalidOperationException);
        journal.Complete(first, 200, "{}");
        journal.Complete(journal.Request("GET", "https://service.example.invalid/orders/42", null), 200, "{}");
        Assert.That(() => journal.Complete(first, 201, "{}"), Throws.InvalidOperationException);
        Assert.That(() => journal.Since(0), Throws.InvalidOperationException);
        Assert.That(journal.Since(1).Single().Sequence, Is.EqualTo(2));
    }

    [Test]
    public void DiagnosticsRemainOwnedAndReportTruncation()
    {
        var journal = new TrafficJournal(Origin, 1);
        var first = journal.Request("GET", "https://service.example.invalid/orders", null);
        journal.Failed(first, "network-loading-failed");
        var second = journal.Request("POST", "https://service.example.invalid/orders", null);
        journal.Failed(second, "response-metadata-unavailable");
        Assert.That(journal.DiagnosticsSince(0).Select(row => row.Reason), Is.EqualTo(new[]
            { "diagnostic-history-truncated", "response-metadata-unavailable" }));
        Assert.That(() => journal.Complete(second, 201, "{}"), Throws.InvalidOperationException);
        Assert.That(journal.Since(0), Is.Empty);
    }

    [Test]
    public void ADeclaredBusinessPassCannotRepairMissingOriginalEvidence()
    {
        var exchange = new NetworkExchange(1, "POST", new Uri(Origin, "/orders"), 201,
            "{\"capture\":\"unavailable\"}", "{\"capture\":\"unavailable\"}", "application/json", 10);
        var validation = new NetworkValidation(exchange, [new Comparison("Status", "201", "201", true)]);
        Assert.That(validation.Passed, Is.False);
        Assert.That(validation.Comparisons.Where(row => !row.Passed).Select(row => row.Name),
            Is.EqualTo(new[] { "API response capture", "API request capture" }));
    }

    [Test]
    public void AbsoluteOperationsAndInsecureOriginsAreRefusedBeforeTransport()
    {
        Assert.That(() => new ApiClient(new Uri("http://service.example.invalid"), TimeSpan.FromSeconds(1)), Throws.ArgumentException);
        using var client = new ApiClient(Origin, TimeSpan.FromSeconds(1));
        foreach (var path in new[] { "https://other.example.invalid/orders", "//other.example.invalid/orders", "/orders#private", "/\\other.example.invalid" })
            Assert.That(async () => await client.PostAsync(path, new JsonObject()), Throws.ArgumentException);
    }

    [Test]
    public async Task OriginalBodyReadRetriesOnlyTheStoredCapture()
    {
        var journal = new TrafficJournal(Origin, 4);
        var accesses = new List<string>();
        var capture = new PassiveTraffic(journal, id =>
        {
            accesses.Add(id);
            if (accesses.Count == 1) throw new InvalidOperationException("Temporary stored-body read failure.");
            return Task.FromResult(new PassiveTraffic.Body(Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"name\":\"Mână\"}")), true));
        });
        Stage(capture, "original");
        await capture.FlushAsync();
        Assert.That(journal.Since(0), Is.Empty);
        await capture.FlushAsync();
        await capture.FlushAsync();
        Assert.That(accesses, Is.EqualTo(new[] { "original", "original" }));
        var row = journal.Since(0).Single();
        Assert.That(row.Status, Is.EqualTo(201));
        Assert.That(row.ContentType, Is.EqualTo("application/json"));
        Assert.That(JsonEvidence.Read(row.ResponseJson)!["name"]!.GetValue<string>(), Is.EqualTo("Mână"));
    }

    [Test]
    public async Task TerminalFailureDuringOriginalBodyReadCannotBeOverwritten()
    {
        var journal = new TrafficJournal(Origin, 4);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var body = new TaskCompletionSource<PassiveTraffic.Body>(TaskCreationOptions.RunContinuationsAsynchronously);
        var capture = new PassiveTraffic(journal, _ =>
        {
            entered.SetResult();
            return body.Task;
        });
        Stage(capture, "original");
        var inFlight = capture.FlushAsync();
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Observe(capture, "Network.loadingFailed", """{"requestId":"original","timestamp":2.2}""");
        body.SetResult(new("{\"capture\":\"candidate\"}", false));
        await inFlight;
        var row = journal.Since(0).Single();
        Assert.That(row.ResponseCaptured, Is.False);
        Assert.That(row.ResponseJson, Does.Contain("network-loading-failed").And.Not.Contain("candidate"));
    }

    private static void Stage(PassiveTraffic capture, string id)
    {
        Observe(capture, "Network.requestWillBeSent", JsonSerializer.Serialize(new
        {
            requestId = id,
            timestamp = 1,
            request = new { method = "POST", url = "https://service.example.invalid/orders", postData = "{}" }
        }));
        Observe(capture, "Network.responseReceived", JsonSerializer.Serialize(new
        {
            requestId = id,
            response = new { status = 201, mimeType = "application/json" }
        }));
        Observe(capture, "Network.loadingFinished", JsonSerializer.Serialize(new { requestId = id, timestamp = 2 }));
    }

    private static void Observe(PassiveTraffic capture, string name, string json)
    {
        using var document = JsonDocument.Parse(json);
        capture.Accept(name, document.RootElement);
    }
}
