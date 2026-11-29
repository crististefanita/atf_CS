using Atf.Core;
using Atf.UI;
namespace Atf.UI.Checks;

public sealed class UiContractTests
{
    [Test]
    public async Task ValidationCapturesOneObservationAndIndependentComparison()
    {
        var engine = new RecordingEngine(); var sink = new RecordingSink(); await new UiActions(engine, sink, TimeSpan.FromSeconds(1)).ExpectTextAsync("Status", "#state", "observed"); Assert.That(engine.Reads, Is.EqualTo(1)); Assert.That(sink.Events, Has.Count.EqualTo(1)); Assert.That(sink.Events[0].Comparisons[0], Is.EqualTo(Comparison.Text("Status", "observed", "observed")));
    }
    [Test]
    public void RejectionRetainsCaptureAndPublicationFailures()
    {
        var engine = new RecordingEngine { CaptureFailure = new InvalidOperationException("capture failure") }; var publication = new ArgumentException("publication failure"); var sink = new RecordingSink { Failure = publication };
        var failure = Assert.ThrowsAsync<BusinessComparisonException>(async () => await new UiActions(engine, sink, TimeSpan.FromSeconds(1)).ExpectTextAsync("Status", "#state", "required"));
        Assert.That(engine.Reads, Is.EqualTo(1)); Assert.That(((List<Exception>)failure!.Data["Atf.Suppressed"]!), Is.EqualTo(new Exception[] { engine.CaptureFailure, publication })); Assert.That(sink.Events[0].Failure, Is.SameAs(failure)); Assert.That(sink.Events[0].Comparisons[0].Passed, Is.False);
    }
    [Test]
    public void FailedMechanicsDoNotEmitCompletionOrReplaceTheirCause()
    {
        var engine = new RecordingEngine { ClickFailure = new InvalidOperationException("click failure") }; var sink = new RecordingSink(); var failure = Assert.ThrowsAsync<InvalidOperationException>(async () => await new UiActions(engine, sink, TimeSpan.FromSeconds(1)).ClickAsync("Click", "#button")); Assert.That(failure, Is.SameAs(engine.ClickFailure)); Assert.That(sink.Events[0].Kind, Is.EqualTo(AuditKind.FAILURE)); Assert.That(sink.Events.Any(e => e.Kind == AuditKind.ACTION), Is.False);
    }
    [Test]
    public void FailedPathObservationPublishesItsOriginalCauseExactlyOnce()
    {
        var original = new InvalidOperationException("URL observation failed");
        var engine = new RecordingEngine { UrlFailure = original };
        var sink = new RecordingSink();
        var failure = Assert.ThrowsAsync<InvalidOperationException>(async () => await new UiActions(engine, sink, TimeSpan.FromSeconds(1)).ExpectPathPrefixAsync("Product route", "/product/"));
        Assert.That(failure, Is.SameAs(original));
        Assert.That(sink.Events, Has.Count.EqualTo(1), "OBSERVATION-CAUSE: Repair hint: publish failed URL observations through the same failure boundary as text observations");
        Assert.That(sink.Events[0].Kind, Is.EqualTo(AuditKind.FAILURE));
        Assert.That(sink.Events[0].Target, Is.EqualTo("page URL"));
        Assert.That(sink.Events[0].Failure, Is.SameAs(original));
    }
    [Test]
    public void ProviderSelectionRejectsMissingAndDuplicateBeforeOpening()
    {
        var pw = new Provider(Engine.Playwright); var se = new Provider(Engine.Selenium); Assert.That(UiEngines.Select(Engine.Selenium, [pw, se]), Is.SameAs(se)); Assert.Throws<InvalidOperationException>(() => UiEngines.Select(Engine.Selenium, [pw])); Assert.Throws<InvalidOperationException>(() => UiEngines.Select(Engine.Playwright, [pw, pw]));
    }
    private sealed class Provider(Engine engine) : IUiEngineProvider { public Engine Engine => engine; public Task<IUiEngine> OpenAsync(RunConfiguration configuration) => throw new Exception("Selection cannot allocate a browser"); }
    private sealed class RecordingSink : IUiAuditSink { public List<UiAuditEvent> Events { get; } = []; public Exception? Failure { get; init; } public Task AcceptAsync(UiAuditEvent observation) { Events.Add(observation); if (Failure != null) throw Failure; return Task.CompletedTask; } }
    private sealed class RecordingEngine : IUiEngine
    {
        public int Reads; public Exception? CaptureFailure { get; init; }
        public Exception? ClickFailure { get; init; }
        public Exception? UrlFailure { get; init; }
        public string Description => "Recording component port";
        public Task NavigateAsync(Uri url) => Task.CompletedTask; public Task FillAsync(string css, string value) => Task.CompletedTask; public Task ClickAsync(string css) { if (ClickFailure != null) throw ClickFailure; return Task.CompletedTask; }
        public Task<string> TextAsync(string css) { Reads++; return Task.FromResult("observed"); }
        public Task<Uri> CurrentUrlAsync() { if (UrlFailure != null) throw UrlFailure; return Task.FromResult(new Uri("https://example.invalid/product/1")); }
        public Task<byte[]> ScreenshotAsync() { if (CaptureFailure != null) throw CaptureFailure; return Task.FromResult(Array.Empty<byte>()); }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
