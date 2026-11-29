using Atf.Core;
using Atf.NUnit;
using Atf.Playwright;
using Atf.Selenium;
using Atf.UI;
using Atf.Tests.UI;
namespace Atf.Tests.Checks.UI;

[TestFixture, Category("UI")]
public sealed class CatalogUiTests : BaseUiTest
{
    protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration) => UiEngines.OpenAsync(configuration, [new PlaywrightProvider(), new SeleniumProvider()]);
    [Test(Description = "Catalog navigation preserves the selected product")]
    public async Task SelectedProductKeepsItsIdentityOnTheDetailPage()
    {
        var catalog = new CatalogPage(UI);
        await catalog.OpenAsync(BaseUrl);
        var selected = await catalog.FirstProductNameAsync();
        await UI.ExpectNonBlankAsync("Catalog product has a name", selected);
        await catalog.OpenFirstProductAsync();
        await new ProductPage(UI).ExpectSelectedNameAsync(selected);
    }
}
