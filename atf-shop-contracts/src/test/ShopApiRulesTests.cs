using System.Text.Json;
using Atf.ShopContracts;
using Atf.Core;

namespace Atf.ShopContracts.Checks;

public sealed class ShopApiRulesTests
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

    [Test]
    public void SharedShopAcceptanceMatchesTheReferenceVerdicts()
    {
        var path = Path.Combine(RunConfiguration.FindRoot(), "atf-shop-contracts", "src", "test", "shop-acceptance.json");
        using var fixture = JsonDocument.Parse(File.ReadAllText(path));
        Assert.That(fixture.RootElement.GetProperty("schemaVersion").GetInt32(), Is.EqualTo(1));
        foreach (var cart in fixture.RootElement.GetProperty("cart").EnumerateArray())
        {
            var line = "{\"product_id\":" + cart.GetProperty("product").GetRawText() + ",\"quantity\":" + cart.GetProperty("quantity").GetString() + "}";
            var request = Exchange("POST", "/carts/cart-a", 200, line, "{}");
            var state = Exchange("GET", "/carts/cart-a", 200, "", "{\"cart_items\":[" + line + "]}");
            var accepted = cart.GetProperty("accepted").GetBoolean();
            Assert.That(ShopApiRules.CartAddition(request, "product-a", 1).Passed, Is.EqualTo(accepted), line);
            Assert.That(ShopApiRules.CartState(state, "product-a", 1).Passed, Is.EqualTo(accepted), line);
        }
        foreach (var order in fixture.RootElement.GetProperty("orders").EnumerateArray())
        {
            var request = JsonSerializer.Serialize(new { cart_id = order.GetProperty("cart") });
            var response = JsonSerializer.Serialize(new { id = order.GetProperty("orderId"), invoice_number = order.GetProperty("invoice"), total = 10 });
            var observed = Exchange("POST", "/invoices", 201, request, response);
            var result = ShopApiRules.Order(observed, "Thanks for your order! INV-123", OrderExpectation.FromUi("10.00", 1), "cart-a");
            Assert.That(result.Passed, Is.EqualTo(order.GetProperty("accepted").GetBoolean()), response);
        }
    }

    private static NetworkExchange Exchange(string method, string target, int status, string request, string response) =>
        new(1, method, new Uri("https://api.example.invalid" + target), status, request, response, "application/json", 100);
}
