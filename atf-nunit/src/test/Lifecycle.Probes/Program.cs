using Atf.Core;
using Atf.NUnit;
using Atf.Reporting;
using Atf.UI;
using NUnit.Framework;
using NUnitLite;
return new AutoRun().Execute(args);

[SetUpFixture, NonParallelizable]
public sealed class ProbeReportSession : UiReportSession;

namespace Atf.Lifecycle.Probes
{
    public abstract class Probe : BaseUiTest
    {
        protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration) => Task.FromResult<IUiEngine>(new RecordingPort(this is CleanupProbe or FailureCleanupProbe));
    }
    public sealed class SuccessProbe : Probe { [Test] public Task Success() => UI.ExpectTextAsync("Component value", "#value", "observed"); }
    public sealed class SkipProbe : Probe { [Test] public void Skip() => Assert.Ignore("Intentional component skip"); }
    public sealed class EmptyProbe : Probe { [Test] public void Empty() { } }
    public sealed class FailureCleanupProbe : Probe { [Test] public Task Failure() => UI.ExpectTextAsync("Original business rejection", "#value", "required"); }
    public sealed class CleanupProbe : Probe { [Test] public Task Cleanup() => UI.ExpectTextAsync("Component value", "#value", "observed"); }
    public sealed class SetupFailureProbe : BaseUiTest
    {
        protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration) => throw new InvalidOperationException("Original setup rejection");
        [Test] public void NeverExecuted() => throw new Exception("BODY-WAS-EXECUTED");
    }
    public sealed class SetupSkipProbe : Probe
    {
        protected override Task PrepareScenarioAsync() { Assert.Ignore("Setup requested an invalid skip"); return Task.CompletedTask; }
        [Test] public void NeverExecuted() => throw new Exception("BODY-WAS-EXECUTED");
    }
    public sealed class DiagnosticPublicationProbe : Probe
    {
        protected override IReportCase AdaptReportCase(ReportCase candidate) => new PublicationFault(candidate, true);
        [Test] public Task RejectedBody() => UI.ExpectTextAsync("Original business rejection", "#value", "required");
    }
    public sealed class CleanupPublicationProbe : Probe
    {
        protected override IReportCase AdaptReportCase(ReportCase candidate) => new PublicationFault(candidate, false);
        [Test] public Task SuccessfulBody() => UI.ExpectTextAsync("Component value", "#value", "observed");
    }
    public sealed class DeferredReleaseProbe : BaseUiTest
    {
        private readonly TaskCompletionSource<ElementState> pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private RecordingPort port = null!;
        protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration)
        {
            port = new RecordingPort(false, () => pending.Task);
            return Task.FromResult<IUiEngine>(port);
        }
        [Test] public async Task LeaveAReadActive()
        {
            await UI.ExpectTextAsync("Component value", "#value", "observed");
            _ = UI.ObserveAsync("#locked");
        }
        [OneTimeTearDown] public async Task DrainAsync()
        {
            pending.SetResult(ElementState.Absent);
            await port.Released.Task.WaitAsync(TimeSpan.FromSeconds(10));
        }
    }

    public sealed class BlockedReadinessProbe : BaseUiTest
    {
        private readonly TaskCompletionSource<ElementState> pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private RecordingPort port = null!;
        private bool readStarted;

        protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration)
        {
            port = new RecordingPort(false, () =>
            {
                readStarted = true;
                return pending.Task;
            });
            return Task.FromResult<IUiEngine>(port);
        }

        [Test] public Task WaitWithinDeadline() => UI.AwaitAsync("Blocked component read", "#locked", "ready",
            () => UI.ObserveAsync("#locked"), _ => true);

        [OneTimeTearDown]
        public async Task DrainTimedOutReadAsync()
        {
            var wasReading = readStarted;
            var captured = port.Captures;
            var releasedBeforeDrain = port.Released.Task.IsCompleted;
            pending.TrySetResult(ElementState.Absent);
            await port.Released.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.That(wasReading, Is.True);
            Assert.That(captured, Is.Zero);
            Assert.That(releasedBeforeDrain, Is.False);
            File.WriteAllText(Path.Combine(Configuration.ReportDirectory, "read-drained.txt"), "Safe release verified");
        }
    }

    internal sealed class PublicationFault(IReportCase original, bool diagnostic) : IReportCase
    {
        public bool Finished => original.Finished;
        public Task ReadyAsync(string browser) => original.ReadyAsync(browser);
        public Task AcceptAsync(UiAuditEvent observation) => original.AcceptAsync(observation);
        public Task FailureAsync(string title, Exception cause, byte[]? image = null) => diagnostic ? throw new IOException("Injected diagnostic publication failure") : original.FailureAsync(title, cause, image);
        public Task SkippedAsync(string reason) => original.SkippedAsync(reason);
        public Task BeginCleanupAsync(Outcome outcome) => !diagnostic ? throw new IOException("Injected cleanup publication failure") : original.BeginCleanupAsync(outcome);
        public Task<Outcome> FinishAsync(Outcome outcome) => original.FinishAsync(outcome);
        public ValueTask DisposeAsync() => original.DisposeAsync();
    }
    internal sealed class RecordingPort(bool rejectCleanup, Func<Task<ElementState>>? observation = null) : IUiEngine
    {
        public string Description => "Recording component port";
        public int Captures { get; private set; }
        public TaskCompletionSource Released { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task NavigateAsync(Uri url) => Task.CompletedTask;
        public Task ClickAsync(string css) => Task.CompletedTask;
        public Task FillAsync(string css, string value) => Task.CompletedTask;
        public Task<string> TextAsync(string css) => Task.FromResult("observed");
        public Task<Uri> CurrentUrlAsync() => Task.FromResult(new Uri("https://component.example.invalid/product/1"));
        public Task<ElementState> ObserveAsync(string selector) => observation?.Invoke() ?? Task.FromResult(ElementState.Absent);
        public Task<byte[]> ScreenshotAsync()
        {
            Captures++;
            return Task.FromResult(Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jKZkAAAAASUVORK5CYII="));
        }
        public ValueTask DisposeAsync()
        {
            File.AppendAllText(Path.Combine(RunConfiguration.Load().ReportDirectory, "closed.txt"), "closed\n");
            Released.TrySetResult();
            if (rejectCleanup) throw new InvalidOperationException("Original cleanup rejection");
            return ValueTask.CompletedTask;
        }
    }
}
