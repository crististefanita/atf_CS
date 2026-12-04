using Atf.Shop.Checks.Fixtures;
using Atf.Shop.Flows;

namespace Atf.Shop.Checks.Flows;

public sealed class ShopJourneyTests
{
    [Test]
    public async Task PreparingTwiceCannotRepeatBrowserTrafficSetup()
    {
        var fixture = new ShopFlowFixture();
        var journey = new ShopJourney(fixture.Actions(), ShopFlowFixture.UiOrigin, ShopFlowFixture.Settings("fixture.properties"));
        await journey.PrepareAsync(ShopScenario.GuestApi);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await journey.PrepareAsync(ShopScenario.GuestApi));
        Assert.That(fixture.CaptureCalls, Is.EqualTo(1));
        Assert.That(fixture.Clicks, Is.Zero);
    }

    [Test]
    public async Task PreparedScenarioCannotBeReplacedBeforePurchaseActions()
    {
        var fixture = new ShopFlowFixture();
        var journey = new ShopJourney(fixture.Actions(), ShopFlowFixture.UiOrigin, ShopFlowFixture.Settings("fixture.properties"));
        await journey.PrepareAsync(ShopScenario.GuestApi);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await journey.PurchaseAsync(ShopScenario.GuestUi));
        Assert.That(fixture.CaptureCalls, Is.EqualTo(1));
        Assert.That(fixture.Clicks, Is.Zero);
    }
}
