using Atf.UI.Checks.Support;

namespace Atf.Playwright.Checks;

public sealed class BrowserComponentTests
{
    [Test]
    [Category("ProviderBrowser")]
    [Explicit("Requires an installed browser and an explicit provider test selection.")]
    public Task VerifyLocalProviderContract() =>
        ProviderBrowserContract.VerifyAsync(new PlaywrightProvider(), typeof(TimeoutException));
}
