using Atf.Core;
using Atf.NUnit;
using Atf.Playwright;
using Atf.Selenium;
using Atf.Shop.Configuration;
using Atf.Shop.Flows;
using Atf.Shop.Pages;
using Atf.UI;

namespace Atf.Shop.Checks.UI;

[TestFixture, Category("UI")]
public sealed class ShopUiTests : BaseUiTest
{
    private ShopJourney? prepared;

    protected override Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration) =>
        UiEngines.OpenAsync(configuration, [new PlaywrightProvider(), new SeleniumProvider()]);

    protected override async Task PrepareScenarioAsync()
    {
        prepared = null;
        var method = TestContext.CurrentContext.Test.MethodName;
        if (method == nameof(NewAccountCanCompletePurchase))
            await PrepareAsync(ShopScenario.NewAccount);
        if (method == nameof(ExistingAccountCanCompletePurchase))
            await PrepareAsync(ShopScenario.ExistingAccount);
    }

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

    [Test(Description = "An existing customer signs in and completes a purchase")]
    public Task ExistingAccountCanCompletePurchase() => PurchaseAsync(ShopScenario.ExistingAccount);

    [Test(Description = "A newly registered and signed-in customer completes a purchase")]
    public Task NewAccountCanCompletePurchase() => PurchaseAsync(ShopScenario.NewAccount);

    [Test(Description = "Configured guest can complete a demo purchase")]
    public Task ConfiguredGuestCanCompletePurchase() => PurchaseAsync(ShopScenario.GuestApi);

    [Test(Description = "Configured guest completes one auditable UI purchase flow")]
    public Task ConfiguredGuestCompletesOneUiOnlyFlow() => PurchaseAsync(ShopScenario.GuestSingleFlow);

    [Test(Description = "Configured guest completes a purchase using UI evidence only")]
    public Task ConfiguredGuestCanCompletePurchaseWithUiEvidenceOnly() => PurchaseAsync(ShopScenario.GuestUi);

    private ShopJourney Journey() => new(UI, BaseUrl, ShopSettings.Load(Configuration.ProjectRoot));

    private async Task PrepareAsync(ShopScenario scenario)
    {
        prepared = Journey();
        await prepared.PrepareAsync(scenario);
    }

    private Task PurchaseAsync(ShopScenario scenario) => (prepared ?? Journey()).PurchaseAsync(scenario);
}
