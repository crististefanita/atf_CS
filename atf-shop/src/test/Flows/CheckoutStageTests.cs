using Atf.Shop.Checks.Fixtures;
using Atf.Shop.Flows;
using Atf.Shop.Validation;
using Atf.ShopContracts;
using Atf.UI;
using static Atf.Shop.Checks.Fixtures.ShopTrafficFixture;

namespace Atf.Shop.Checks.Flows;

public sealed class CheckoutStageTests
{
    [Test]
    public void RejectedOrderKeepsTheOriginalExchangeWithoutReplayingConfirmation()
    {
        var rejected = Exchange("POST", "/invoices/guest", 409,
            "{\"cart_id\":\"cart-a\"}", "{\"message\":\"The demo could not create the invoice\"}");
        var fixture = new ShopFlowFixture { Rows = [rejected] };
        var ui = fixture.Actions();
        var order = new OrderExpectation(12.35m, 2);
        var stage = new CheckoutStage(ui, ShopFlowFixture.Settings("fixture.properties"), new ShopEvidence(ui, false),
            ScenarioPolicy.For(ShopScenario.GuestApi), new CatalogStage.PreparedProduct("product-a", order, 0));
        var primary = Assert.ThrowsAsync<BusinessComparisonException>(async () => await stage.OrderAsync("cart-a"))!;
        Assert.That(primary.Message, Does.Contain("Original order request returned HTTP 409"));
        Assert.That(fixture.Clicks, Is.EqualTo(1));
        var proof = fixture.Events.Single(item => item.Title == "Order attempt did not settle");
        Assert.That(proof.Exchanges.Single().Exchange, Is.SameAs(rejected));
        Assert.That(proof.Exchanges.Single().Comparisons.Any(row => row.Name == "API HTTP status" && !row.Passed), Is.True);
    }
}
