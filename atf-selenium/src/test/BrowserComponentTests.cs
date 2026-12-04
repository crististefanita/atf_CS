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
}
