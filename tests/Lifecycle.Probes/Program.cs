using Atf.Core;
using Atf.NUnit;
using Atf.UI;
using NUnit.Framework;
using NUnitLite;
return new AutoRun().Execute(args);

namespace Atf.Lifecycle.Probes
{
    public abstract class Probe : BaseUiTest
    {
        protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration) => Task.FromResult<IUiEngine>(new RecordingPort(GetType().Name.Contains("Cleanup", StringComparison.Ordinal)));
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
    internal sealed class RecordingPort(bool rejectCleanup) : IUiEngine
    {
        public string Description => "Recording component port";
        public Task NavigateAsync(Uri url) => Task.CompletedTask;
        public Task ClickAsync(string css) => Task.CompletedTask;
        public Task FillAsync(string css, string value) => Task.CompletedTask;
        public Task<string> TextAsync(string css) => Task.FromResult("observed");
        public Task<Uri> CurrentUrlAsync() => Task.FromResult(new Uri("https://component.example.invalid/product/1"));
        public Task<byte[]> ScreenshotAsync() => Task.FromResult(Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jKZkAAAAASUVORK5CYII="));
        public ValueTask DisposeAsync() { File.AppendAllText(Path.Combine(RunConfiguration.Load().ReportDirectory, "closed.txt"), "closed\n"); if (rejectCleanup) throw new InvalidOperationException("Original cleanup rejection"); return ValueTask.CompletedTask; }
    }
}
