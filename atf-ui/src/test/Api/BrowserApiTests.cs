using Atf.Api;
using Atf.Core;
using Atf.UI.Api;

namespace Atf.UI.Checks.Api;

public sealed class BrowserApiTests
{
    [Test]
    public async Task SuccessfulApiWaitDoesNotQueryOrPublishUnrelatedDiagnostics()
    {
        var captured = new NetworkExchange(2, "POST", new Uri("https://api.example.invalid/orders"), 201, "{}", "{}", "application/json", 1);
        var fixture = new Fixture { Rows = [captured] };
        var exchange = await new BrowserApi(fixture.Actions(), true)
            .SingleMutationAsync(0, row => BrowserApi.Route(row, "POST", "/orders"), "order");
        Assert.That(exchange, Is.SameAs(captured));
        Assert.That(fixture.DiagnosticQueries, Is.Zero);
        Assert.That(fixture.Events, Is.Empty);
    }

    [Test]
    public void UiOnlyFailedWaitNeverQueriesCaptureDiagnostics()
    {
        var fixture = new Fixture();
        Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await new BrowserApi(fixture.Actions(), false).AwaitAsync(0, _ => false, "UI-only settlement"));
        Assert.That(fixture.DiagnosticQueries, Is.Zero);
        Assert.That(fixture.Events.Single().Kind, Is.EqualTo(AuditKind.FAILURE));
    }

    [Test]
    public void FailedApiWaitKeepsItsPrimaryFailureAndAddsOnlySafeSourceCodes()
    {
        var fixture = new Fixture();
        var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await new BrowserApi(fixture.Actions(), true).AwaitAsync(0, _ => false, "invoice"))!;
        Assert.That(primary, Is.SameAs(fixture.Events.Single().Failure));
        Assert.That(fixture.DiagnosticQueries, Is.EqualTo(1));
        var diagnostic = ((List<Exception>)primary.Data["Atf.Suppressed"]!).Single();
        Assert.That(diagnostic.Message, Does.Contain("POST/network-loading-failed").And.Not.Contain("https://"));
    }

    [Test]
    public void DiagnosticLookupFailureCannotMaskTheWaitOrExposeProtocolDetails()
    {
        var fixture = new Fixture { DiagnosticFailure = true };
        var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await new BrowserApi(fixture.Actions(), true).AwaitAsync(0, _ => false, "invoice"))!;
        Assert.That(primary, Is.SameAs(fixture.Events.Single().Failure));
        var diagnostic = ((List<Exception>)primary.Data["Atf.Suppressed"]!).Single();
        Assert.That(diagnostic.Message, Is.EqualTo("Passive capture source diagnostics unavailable."));
        Assert.That(diagnostic.InnerException, Is.Null);
        Assert.That(diagnostic.ToString(), Does.Not.Contain("private"));
    }

    private sealed class Fixture : IUiEngine, IUiAuditSink
    {
        public string Description => "Passive traffic component port";
        public List<UiAuditEvent> Events { get; } = [];
        public IReadOnlyList<NetworkExchange> Rows { get; init; } = [];
        public bool DiagnosticFailure { get; init; }
        public int DiagnosticQueries { get; private set; }

        public UiActions Actions() => new(this, this, TimeSpan.FromSeconds(1));

        public Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => Task.FromResult(Rows);

        public Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker)
        {
            DiagnosticQueries++;
            if (DiagnosticFailure) throw new InvalidOperationException("private token and https://private.invalid");
            return Task.FromResult<IReadOnlyList<TrafficJournal.Diagnostic>>([new(1, "POST", "network-loading-failed")]);
        }

        public Task<byte[]> ScreenshotAsync() => Task.FromResult<byte[]>([]);

        public Task AcceptAsync(UiAuditEvent observation)
        {
            Events.Add(observation);
            return Task.CompletedTask;
        }

        public Task NavigateAsync(Uri url) => throw UnexpectedOperation();
        public Task ClickAsync(string selector) => throw UnexpectedOperation();
        public Task FillAsync(string selector, string value) => throw UnexpectedOperation();
        public Task<string> TextAsync(string selector) => throw UnexpectedOperation();
        public Task<Uri> CurrentUrlAsync() => throw UnexpectedOperation();
        public Task<ElementState> ObserveAsync(string selector) => throw UnexpectedOperation();
        public Task CaptureTrafficAsync(Uri origin) => throw UnexpectedOperation();
        public Task<long> TrafficMarkerAsync() => throw UnexpectedOperation();
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        private static AssertionException UnexpectedOperation() =>
            new("Passive traffic observation must not operate the browser or replay a request.");
    }
}
