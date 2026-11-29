using Atf.Core;
using Atf.Playwright;
using Microsoft.Playwright;
using System.Reflection;
namespace Atf.Playwright.Checks;

public sealed class CleanupTests
{
    [Test]
    public async Task EveryOwnerIsReleasedAndTheFirstCauseSurvivesRuntimeDisposal()
    {
        var calls = new List<string>();
        var first = new InvalidOperationException("context close failure");
        var second = new ArgumentException("browser close failure");
        var third = new IOException("runtime close failure");
        var context = ReleaseProbe.Create<IBrowserContext>(calls, "context", first);
        var browser = ReleaseProbe.Create<IBrowser>(calls, "browser", second);
        var runtime = ReleaseProbe.Create<IPlaywright>(calls, "runtime", third);
        var engine = new PlaywrightEngine(runtime, browser, context, null!);
        var observed = Assert.ThrowsAsync<InvalidOperationException>(async () => await engine.DisposeAsync());
        Assert.That(observed, Is.SameAs(first));
        Assert.That(calls, Is.EqualTo(new[] { "context", "browser", "runtime" }));
        Assert.That(first.Data["Atf.Suppressed"], Is.EqualTo(new Exception[] { second, third }));
        await engine.DisposeAsync();
        Assert.That(calls, Has.Count.EqualTo(3));
    }
}

public class ReleaseProbe : DispatchProxy
{
    private List<string> calls = null!;
    private string label = "";
    private Exception failure = null!;
    public static T Create<T>(List<string> calls, string label, Exception failure) where T : class
    {
        var value = DispatchProxy.Create<T, ReleaseProbe>();
        var probe = (ReleaseProbe)(object)value;
        probe.calls = calls; probe.label = label; probe.failure = failure;
        return value;
    }
    protected override object? Invoke(MethodInfo? method, object?[]? arguments)
    {
        calls.Add(label);
        if (method?.Name == "CloseAsync") return Task.FromException(failure);
        if (method?.Name == "Dispose") throw failure;
        throw new InvalidOperationException("Unexpected component call: " + method?.Name);
    }
}
