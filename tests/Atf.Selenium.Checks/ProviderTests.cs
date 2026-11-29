using Atf.Core;
using Atf.Selenium;
namespace Atf.Selenium.Checks;

public sealed class ProviderTests
{
    [Test]
    public void ProviderIdentityAndWrongEngineAdmissionDoNotLaunchABrowser()
    {
        var provider = new SeleniumProvider();
        Assert.That(provider.Engine, Is.EqualTo(Engine.Selenium));
        var configuration = new RunConfiguration(".", Engine.Playwright, true, TimeSpan.FromSeconds(1), 800, 600, new Uri("https://example.invalid"), null, null, "reports");
        Assert.ThrowsAsync<ArgumentException>(async () => await provider.OpenAsync(configuration));
    }
}
