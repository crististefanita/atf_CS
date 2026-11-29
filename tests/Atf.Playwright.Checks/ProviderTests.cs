using Atf.Core;
using Atf.Playwright;
namespace Atf.Playwright.Checks;

public sealed class ProviderTests
{
    [Test]
    public void ProviderIdentityAndWrongEngineAdmissionDoNotLaunchABrowser()
    {
        var provider = new PlaywrightProvider();
        Assert.That(provider.Engine, Is.EqualTo(Engine.Playwright));
        var configuration = new RunConfiguration(".", Engine.Selenium, true, TimeSpan.FromSeconds(1), 800, 600, new Uri("https://example.invalid"), null, null, "reports");
        Assert.ThrowsAsync<ArgumentException>(async () => await provider.OpenAsync(configuration));
    }
}
