using Atf.Core;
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
        var failure = fixture.Events.Single(item => item.Title == "Order and invoice are displayed");
        var proof = fixture.Events.Single(item => item.Title == "Order attempt did not settle");
        var orderValidation = proof.Exchanges.Single();
        var status = orderValidation.Comparisons.Single(row => row.Name == "API HTTP status");
        Assert.That(primary.Message, Does.Contain("Original order request returned HTTP 409"), "Keep HTTP 409 as the primary reason");
        Assert.That(failure.Kind, Is.EqualTo(AuditKind.FAILURE), "Publish a failed confirmation observation");
        Assert.That(failure.Failure, Is.SameAs(primary), "Keep the original rejection as the readiness cause");
        Assert.That(fixture.Clicks, Is.EqualTo(1), "Confirm the order once");
        Assert.That(fixture.OrderConfirmationReads, Is.EqualTo(1), "Retain one snapshot before stopping on HTTP 409");
        Assert.That(orderValidation.Exchange, Is.SameAs(rejected), "Retain the rejected exchange");
        Assert.That(status, Is.EqualTo(new Comparison("API HTTP status", "HTTP 2xx", "409", false)),
            "Compare the expected and observed order statuses");
        Assert.That(proof.Comparisons, Is.EqualTo(new[]
        {
            new Comparison("Order confirmation", "Thanks for your order! and one complete invoice number", "", false),
            new Comparison("Observed order mutations", "1", "1", true)
        }), "Publish the missing confirmation and the captured mutation count");
        Assert.That(primary.Data["Atf.Suppressed"], Is.EqualTo(new[] { proof.Failure }), "Keep the audit rejection secondary");
    }
}
