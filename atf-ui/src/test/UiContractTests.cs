using Atf.Core;
using Atf.UI;
using System.Text.Json;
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
    public async Task ReadinessYieldsTheObservedValueAndKeepsMechanicsOutOfTheReport()
    {
        var engine = new RecordingEngine();
        var sink = new RecordingSink();
        var actions = new UiActions(engine, sink, TimeSpan.FromSeconds(1));
        var observations = 0;
        var result = await actions.AwaitAsync("Wait for ready state", "#state", "ready",
            () => Task.FromResult(++observations == 1 ? "waiting" : "ready"), state => state == "ready");
        Assert.That(result, Is.EqualTo("ready"));
        Assert.That(observations, Is.EqualTo(2));
        Assert.That(sink.Events, Is.Empty);

        var original = new InvalidOperationException("Readiness comparator failed");
        var failure = Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await actions.AwaitAsync("Wait for ready state", "#state", () => Task.FromResult(new[] { "safe value" }), _ => throw original));
        Assert.That(failure, Is.SameAs(original));
        Assert.That(sink.Events.Single().Comparisons.Single().Actual, Does.Contain("observed entries=1"));
    }

    [Test]
    public void ReadinessDiagnosticsBindExpectationAndWithholdArbitraryObservedText()
    {
        var engine = new RecordingEngine();
        var sink = new RecordingSink();
        var actions = new UiActions(engine, sink, TimeSpan.FromMilliseconds(20));
        var failure = Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await actions.AwaitAsync("Wait for ready state", "#state", "ready",
                () => Task.FromResult("possibly sensitive state"), state => state == "ready"));
        var proof = sink.Events.Single();
        Assert.That(proof.Kind, Is.EqualTo(AuditKind.FAILURE));
        Assert.That(proof.Failure, Is.SameAs(failure));
        Assert.That(proof.Comparisons.Single().Expected, Is.EqualTo("ready"));
        Assert.That(proof.Comparisons.Single().Actual, Does.Contain("20 ms budget").And.Not.Contain("possibly sensitive state"));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task ReadinessDeadlineStopsBlockedReadsWithoutRacingCaptureOrRelease(bool synchronous)
    {
        var clock = new ObservationClock();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new TaskCompletionSource<ElementState>(TaskCreationOptions.RunContinuationsAsynchronously);
        var callbackEnded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var engine = new RecordingEngine
        {
            Observation = () =>
            {
                entered.SetResult();
                return synchronous ? Task.FromResult(pending.Task.GetAwaiter().GetResult()) : pending.Task;
            }
        };
        var sink = new RecordingSink();
        var budget = TimeSpan.FromSeconds(1);
        var safety = TimeSpan.FromSeconds(5);
        var actions = new UiActions(engine, sink, budget, clock);
        var readiness = actions.AwaitAsync("Wait for ready state", "#state", "ready", async () =>
        {
            try
            {
                await actions.ObserveAsync("#state");
                return await actions.ObserveAsync("#late-read");
            }
            finally { callbackEnded.SetResult(); }
        }, _ => true);

        try
        {
            await entered.Task.WaitAsync(safety);
            clock.Expire(budget);
            var failure = Assert.ThrowsAsync<BusinessComparisonException>(async () => await readiness.WaitAsync(safety))!;
            var proof = sink.Events.Single();
            Assert.That(proof.Failure, Is.SameAs(failure));
            Assert.That(proof.Kind, Is.EqualTo(AuditKind.FAILURE));
            Assert.That(proof.Comparisons.Single().Actual, Does.Contain("browser release waits for active read"));
            Assert.That(engine.Screenshots, Is.Zero);
            Assert.ThrowsAsync<InvalidOperationException>(async () => await actions.ClickAsync("Click", "#button"));
            Assert.That(engine.Clicks, Is.Zero);
            Assert.That(await actions.ReleaseBrowserAsync().WaitAsync(safety), Is.False);
            Assert.That(engine.Closed.Task.IsCompleted, Is.False);
        }
        finally { pending.TrySetResult(ElementState.Absent); }

        await callbackEnded.Task.WaitAsync(safety);
        await engine.Closed.Task.WaitAsync(safety);
        Assert.That(engine.Reads, Is.EqualTo(1));
        Assert.That(engine.Screenshots, Is.Zero);
        Assert.That(engine.Releases, Is.EqualTo(1));
        Assert.That(sink.Events, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ReadinessRejectsPositiveObservationAtDeadlineBeforeTimerFires()
    {
        var clock = new ObservationClock();
        var budget = TimeSpan.FromSeconds(1);
        var engine = new RecordingEngine
        {
            Observation = () =>
            {
                clock.Expire(budget, signalTimer: false);
                return Task.FromResult(ElementState.Absent);
            }
        };
        var sink = new RecordingSink();
        var actions = new UiActions(engine, sink, budget, clock);
        var failure = Assert.ThrowsAsync<BusinessComparisonException>(async () => await actions.AwaitAsync(
            "Wait for ready state", "#state", "ready", () => actions.ObserveAsync("#state"), _ => true));

        var proof = sink.Events.Single();
        Assert.That(proof.Failure, Is.SameAs(failure));
        Assert.That(proof.Kind, Is.EqualTo(AuditKind.FAILURE));
        Assert.That(proof.Comparisons.Single().Passed, Is.False);
        Assert.That(engine.Reads, Is.EqualTo(1));
        Assert.That(engine.Screenshots, Is.Zero);
        Assert.That(await actions.ReleaseBrowserAsync(), Is.True);
    }

    [Test]
    public void CheckpointRetainsTheOriginalExchangeWhenTheApiOracleFails()
    {
        var uri = new Uri("https://example.invalid/api/orders");
        var exchange = new NetworkExchange(41, "POST", uri, 403, "{}", "{}", "application/json", 100);
        var validation = new NetworkValidation(exchange, [new Comparison("HTTP status", "201", "403", false)]);
        var sink = new RecordingSink();
        var engine = new RecordingEngine();
        var actions = new UiActions(engine, sink, TimeSpan.FromSeconds(1));
        var failure = Assert.ThrowsAsync<BusinessComparisonException>(async () =>
            await actions.CheckpointAsync("Order complete", "#status",
                [Comparison.Text("UI status", "Order saved", "Order saved")], [validation]));
        var proof = sink.Events.Single();
        Assert.That(proof.Kind, Is.EqualTo(AuditKind.VALIDATION));
        Assert.That(proof.Failure, Is.SameAs(failure));
        Assert.That(proof.Exchanges.Single().Exchange, Is.SameAs(exchange));
        Assert.That(proof.Comparisons.Single().Passed, Is.True);
    }

    [Test]
    public void DomSnapshotKeepsFirstMatchStateAndTotalCount()
    {
        using var present = JsonDocument.Parse("""
            { "text":"first", "value":"1", "href":"/first", "selectedText":"One",
              "display":"none", "visibility":"visible", "visible":false, "enabled":true, "count":2, "width":0, "height":0 }
            """);
        using var absent = JsonDocument.Parse("{}");
        var state = DomSnapshot.Read(present.RootElement);
        Assert.That(state, Is.EqualTo(new ElementState("first", "1", "/first", "One", "none", "visible", false, true, 2, 0, 0)));
        Assert.That(DomSnapshot.Read(absent.RootElement), Is.SameAs(ElementState.Absent));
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
        public Func<Task<ElementState>>? Observation { get; init; }
        public int Clicks { get; private set; }
        public int Screenshots { get; private set; }
        public int Releases { get; private set; }
        public TaskCompletionSource Closed { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public string Description => "Recording component port";
        public Task NavigateAsync(Uri url) => Task.CompletedTask; public Task FillAsync(string css, string value) => Task.CompletedTask; public Task ClickAsync(string css) { Clicks++; if (ClickFailure != null) throw ClickFailure; return Task.CompletedTask; }
        public Task<string> TextAsync(string css) { Reads++; return Task.FromResult("observed"); }
        public Task<ElementState> ObserveAsync(string selector) { Reads++; return Observation?.Invoke() ?? Task.FromResult(ElementState.Absent); }
        public Task<Uri> CurrentUrlAsync() { if (UrlFailure != null) throw UrlFailure; return Task.FromResult(new Uri("https://example.invalid/product/1")); }
        public Task<byte[]> ScreenshotAsync() { Screenshots++; if (CaptureFailure != null) throw CaptureFailure; return Task.FromResult(Array.Empty<byte>()); }
        public ValueTask DisposeAsync() { Releases++; Closed.TrySetResult(); return ValueTask.CompletedTask; }
    }

    private sealed class ObservationClock : TimeProvider
    {
        private long ticks;
        private ControlledTimer? timer;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Volatile.Read(ref ticks);
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) =>
            timer = new ControlledTimer(callback, state);

        public void Expire(TimeSpan budget, bool signalTimer = true)
        {
            Volatile.Write(ref ticks, budget.Ticks);
            if (signalTimer) timer!.Fire();
        }

        private sealed class ControlledTimer(TimerCallback callback, object? state) : ITimer
        {
            public void Fire() => callback(state);
            public bool Change(TimeSpan dueTime, TimeSpan period) => true;
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }
}
