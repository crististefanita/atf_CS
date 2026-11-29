using Atf.Selenium;
using OpenQA.Selenium;
using System.Reflection;
namespace Atf.Selenium.Checks;

public sealed class CleanupTests
{
    [Test]
    public async Task DriverFailureCannotSkipServiceReleaseOrReplaceItsOriginalCause()
    {
        var calls = new List<string>();
        var first = new InvalidOperationException("driver quit failure");
        var second = new ArgumentException("service release failure");
        var driver = DispatchProxy.Create<IWebDriver, DriverReleaseProbe>();
        ((DriverReleaseProbe)driver).Calls = calls;
        ((DriverReleaseProbe)driver).Failure = first;
        var engine = new SeleniumEngine(driver, new ServiceRelease(calls, second), TimeSpan.FromSeconds(1));
        var observed = Assert.ThrowsAsync<InvalidOperationException>(async () => await engine.DisposeAsync());
        Assert.That(observed, Is.SameAs(first));
        Assert.That(calls, Is.EqualTo(new[] { "driver.Quit", "service.Dispose" }));
        Assert.That(first.Data["Atf.Suppressed"], Is.EqualTo(new Exception[] { second }));
        await engine.DisposeAsync();
        Assert.That(calls, Has.Count.EqualTo(2));
    }
    private sealed class ServiceRelease(List<string> calls, Exception failure) : IDisposable
    {
        public void Dispose() { calls.Add("service.Dispose"); throw failure; }
    }
}
public class DriverReleaseProbe : DispatchProxy
{
    public List<string> Calls { get; set; } = null!;
    public Exception Failure { get; set; } = null!;
    protected override object? Invoke(MethodInfo? method, object?[]? arguments)
    {
        Calls.Add("driver." + method?.Name);
        if (method?.Name == "Quit") throw Failure;
        throw new IOException("Unexpected repeated driver release");
    }
}
