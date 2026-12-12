using System.Net;
using System.Net.Sockets;
using Atf.Core;
using Atf.UI.Checks.Support;
using OpenQA.Selenium;

namespace Atf.Selenium.Checks;

public sealed class BrowserComponentTests
{
    [Test]
    [Category("ProviderBrowser")]
    [Explicit("Requires an installed browser and an explicit provider test selection.")]
    public Task VerifyLocalProviderContract() =>
        ProviderBrowserContract.VerifyAsync(new SeleniumProvider(), typeof(WebDriverTimeoutException));

    [Test]
    [Category("ProviderBrowser")]
    [Explicit("Requires an installed browser and an explicit provider test selection.")]
    public async Task AStalledPageReturnsTheNativeNavigationTimeout()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var url = new Uri($"http://{listener.LocalEndpoint}/");
        var timeout = TimeSpan.FromSeconds(15);
        var configuration = new RunConfiguration(RunConfiguration.FindRoot(), Engine.Selenium, true,
            timeout, 900, 700, url,
            Environment.GetEnvironmentVariable("ATF_UI_BROWSER_BINARY"),
            Environment.GetEnvironmentVariable("ATF_UI_DRIVER_BINARY"), "artifacts/test-results");
        await using var engine = await new SeleniumProvider().OpenAsync(configuration);
        using var acceptCancellation = new CancellationTokenSource();
        // Leave the loopback connection open without sending a page.
        var incoming = listener.AcceptTcpClientAsync(acceptCancellation.Token);
        try
        {
            var failure = Assert.ThrowsAsync<WebDriverTimeoutException>(() => engine.NavigateAsync(url));
            Assert.That(incoming.IsCompletedSuccessfully, Is.True, "Chrome must reach the local fixture.");
            TestContext.Out.WriteLine($"{engine.Description}; page load deadline: {timeout.TotalSeconds}s");
            TestContext.Out.WriteLine($"{failure!.GetType().FullName}: {failure.Message}");
        }
        finally
        {
            await acceptCancellation.CancelAsync();
            try { (await incoming).Dispose(); }
            catch (OperationCanceledException) when (acceptCancellation.IsCancellationRequested) { }
        }
    }
}
