using Atf.Core;
using Atf.Shop.Validation;

namespace Atf.Shop.Checks;

public sealed class ShopValidationTests
{
    [Test]
    public void SuccessfulStatusCannotQualifyAnUnavailableRegistrationBody()
    {
        var result = ShopApiRules.Registration(Exchange("POST", "/users/register", 201, "{}",
            "{\"capture\":\"unavailable\",\"reason\":\"original-response-not-readable\"}"));
        Assert.That(result.Passed, Is.False);
        Assert.That(result.Comparisons.Any(row => row.Name == "API response capture" && !row.Passed), Is.True);
    }

    [Test]
    public void RejectedOrTokenlessLoginCannotProveAnAuthenticatedSession()
    {
        const string accepted = "{\"access_token\":\"[redacted]\"}";
        Assert.That(ShopApiRules.Login(Exchange("POST", "/users/login", 200, "{}", accepted)).Passed, Is.True);
        Assert.That(ShopApiRules.Login(Exchange("POST", "/users/login", 401, "{}", accepted)).Passed, Is.False);
        foreach (var unavailable in new[] { "{}", "{\"access_token\":\"[absent]\"}" })
            Assert.That(ShopApiRules.Login(Exchange("POST", "/users/login", 200, "{}", unavailable)).Passed, Is.False);
    }

    [Test]
    public void TotalsAreFixedBeforeTheCreatedOrderIsObserved()
    {
        var order = OrderExpectation.FromUi("12.35", 2);
        Assert.That(order.Total, Is.EqualTo(24.70m));
        Assert.That(OrderExpectation.Money("$24.70", order.Total), Is.True);
        foreach (var invalid in new[] { "$24.71", "24.70", "$2,470", "$24.70 extra" })
            Assert.That(OrderExpectation.Money(invalid, order.Total), Is.False);
        Assert.Throws<InvalidDataException>(() => OrderExpectation.FromUi("1,234.50", 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => OrderExpectation.FromUi("0.00", 2));
    }

    [Test]
    public void InvoiceTokensRejectPrefixesAmbiguityAndDamagedIdentifiers()
    {
        Assert.That(OrderExpectation.Invoice("Thanks for your order! INV-202600001."), Is.EqualTo("INV-202600001"));
        foreach (var invalid in new[] { "INV-", "prefixINV-123", "X-INV-123", "INV-1/extra", "INV-1 INV-2", "Thanks for your order!" })
            Assert.That(OrderExpectation.Invoice(invalid), Is.Empty, invalid);
    }

    [Test]
    public void OrderMustMatchItsUiInvoiceActiveCartAndIndependentTotal()
    {
        var expected = OrderExpectation.FromUi("12.35", 2);
        const string request = "{\"cart_id\":\"cart-a\"}";
        const string response = "{\"id\":\"order-a\",\"invoice_number\":\"INV-123\",\"total\":24.70}";
        const string confirmation = "Thanks for your order! INV-123";
        bool Pass(string posted, string observed, int status = 201) =>
            ShopApiRules.Order(Exchange("POST", "/invoices", status, posted, observed), confirmation, expected, "cart-a").Passed;
        Assert.That(Pass(request, response), Is.True);
        Assert.That(Pass(request, response, 200), Is.True);
        Assert.That(Pass(request, response.Replace("24.70", "12.35")), Is.False);
        Assert.That(Pass(request, response.Replace("24.70", "\"24.70\"")), Is.False);
        Assert.That(Pass(request, response.Replace("INV-123", "INV-other")), Is.False);
        Assert.That(Pass(request, response.Replace("order-a", "")), Is.False);
        Assert.That(Pass(request.Replace("cart-a", "cart-b"), response), Is.False);
    }

    [Test]
    public void CartRequestAndReadStateMustAgreeOnProductAndQuantity()
    {
        var added = Exchange("POST", "/carts/cart-a", 200, "{\"product_id\":\"p1\",\"quantity\":2}", "{}");
        var state = Exchange("GET", "/carts/cart-a", 200, "", "{\"cart_items\":[{\"product_id\":\"p1\",\"quantity\":2}]}");
        Assert.That(ShopApiRules.CartAddition(added, "p1", 2).Passed, Is.True);
        Assert.That(ShopApiRules.CartAddition(added, "p2", 2).Passed, Is.False);
        Assert.That(ShopApiRules.CartAddition(added, "p1", 1).Passed, Is.False);
        Assert.That(ShopApiRules.CartState(state, "p1", 2).Passed, Is.True);
        Assert.That(ShopApiRules.CartState(state, "p1", 3).Passed, Is.False);
    }

    [Test]
    public void ProductAndPaymentEvidenceCannotBorrowAnUnrelatedObservation()
    {
        var detail = Exchange("GET", "/products/p1", 200, "", "{\"id\":\"p1\",\"name\":\"Pliers\"}");
        var payment = Exchange("POST", "/payment/check", 200, "{\"payment_method\":\"cash-on-delivery\"}", "{\"message\":\"Payment was successful\"}");
        Assert.That(ShopApiRules.Product(detail, "Pliers", "p1").Passed, Is.True);
        Assert.That(ShopApiRules.Product(detail, "Pliers", "p2").Passed, Is.False);
        Assert.That(ShopApiRules.Payment(payment, "Cash on Delivery").Passed, Is.True);
        Assert.That(ShopApiRules.Payment(payment, "Other method").Passed, Is.False);
    }

    internal static NetworkExchange Exchange(string method, string target, int status, string request, string response) =>
        new(1, method, new Uri("https://api.example.invalid" + target), status, request, response, "application/json", 100);
}
