using Atf.Core;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Net;

namespace Atf.ShopContracts;

/// <summary>Evaluates the original browser exchanges against independent Shop expectations.</summary>
public static class ShopApiRules
{
    public static NetworkValidation Product(NetworkExchange detail, string expectedName, string expectedId)
    {
        var body = Read(detail.ResponseJson);
        return Create(detail, 200, Comparison.Text("API product id", expectedId, Text(body, "id")),
            Comparison.Text("API product name", expectedName, Text(body, "name")));
    }

    public static NetworkValidation Search(NetworkExchange search, string name, string id)
    {
        var found = Children(Read(search.ResponseJson), "data")
            .Any(product => Text(product, "id") == id && Text(product, "name") == name);
        var query = Text(Read(search.RequestJson), "q", Query(search.Url, "q"));
        return Create(search, 200, Comparison.Text("API search query", name, query),
            new Comparison("API selected product belongs to search", name + " / " + id,
                found ? name + " / " + id : "missing from search result", found));
    }

    public static NetworkValidation Registration(NetworkExchange exchange) => Create(exchange, 0,
        new Comparison("Registration request route", "POST /users/register", exchange.Method + " " + exchange.Url.AbsolutePath,
            exchange.Method == "POST" && exchange.Url.AbsolutePath == "/users/register"));

    public static NetworkValidation Login(NetworkExchange exchange)
    {
        var body = Read(exchange.ResponseJson);
        var token = new[] { "access_token", "accessToken", "token" }.Any(key => Text(body, key) == "[redacted]");
        const string expected = "present token, value redacted";
        return Create(exchange, 200, new Comparison("API login token", expected, token ? expected : "token unavailable", token));
    }

    public static NetworkValidation CartAddition(NetworkExchange exchange, string productId, int quantity)
    {
        var request = Read(exchange.RequestJson);
        return Create(exchange, 200, Comparison.Text("API cart request product", productId, Text(request, "product_id")),
            new Comparison("API cart request quantity", quantity.ToString(CultureInfo.InvariantCulture), Text(request, "quantity"),
                Integral(request, "quantity", quantity)));
    }

    public static NetworkValidation CartState(NetworkExchange exchange, string productId, int quantity)
    {
        var found = Children(Read(exchange.ResponseJson), "cart_items")
            .Any(item => Text(item, "product_id") == productId && Integral(item, "quantity", quantity));
        var expected = $"{productId} quantity={quantity.ToString(CultureInfo.InvariantCulture)}";
        return Create(exchange, 200, new Comparison("API cart contains configured line", expected,
            found ? expected : "matching line absent", found));
    }

    public static NetworkValidation Payment(NetworkExchange exchange, string configured) => Create(exchange, 200,
        Comparison.Text("API payment method", configured.ToLowerInvariant().Replace(' ', '-'), Text(Read(exchange.RequestJson), "payment_method")),
        Comparison.Text("API payment confirmation", "Payment was successful", Text(Read(exchange.ResponseJson), "message")));

    public static NetworkValidation Order(NetworkExchange exchange, string confirmation, OrderExpectation expected, string cartId)
    {
        var body = Read(exchange.ResponseJson);
        var invoice = Text(body, "invoice_number");
        var total = Field(body, "total") as JsonValue;
        var orderId = Field(body, "id") is JsonValue value && value.GetValueKind() == JsonValueKind.String
            ? value.GetValue<string>()
            : "";
        return Create(exchange, 0, Comparison.NonBlank("API order id", orderId),
            Comparison.NonBlank("API invoice number", invoice),
            Comparison.Text("UI/API invoice correlation", invoice, OrderExpectation.Invoice(confirmation)),
            new Comparison("API order total", OrderExpectation.Amount(expected.Total), Text(body, "total"),
                total?.GetValueKind() == JsonValueKind.Number && total.TryGetValue<decimal>(out var amount) && amount == expected.Total),
            Comparison.Text("API order uses active cart", cartId, Text(Read(exchange.RequestJson), "cart_id")));
    }

    private static NetworkValidation Create(NetworkExchange exchange, int expectedStatus, params Comparison[] rows)
    {
        var success = expectedStatus == 0 ? exchange.Status is >= 200 and < 300 : exchange.Status == expectedStatus;
        return new NetworkValidation(exchange,
        [
            new Comparison("API HTTP status", expectedStatus == 0 ? "HTTP 2xx" : expectedStatus.ToString(CultureInfo.InvariantCulture),
                exchange.Status.ToString(CultureInfo.InvariantCulture), success),
            new Comparison("API response content type", "application/json", exchange.ContentType,
                exchange.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase)),
            .. rows
        ]);
    }

    private static JsonNode? Read(string content) => string.IsNullOrWhiteSpace(content) ? null : JsonNode.Parse(content);
    private static JsonNode? Field(JsonNode? node, string key) => (node as JsonObject)?[key];
    private static string Text(JsonNode? node, string key, string fallback = "") => Field(node, key) switch
    {
        null => fallback,
        JsonValue value => value.ToString(),
        _ => ""
    };
    private static IEnumerable<JsonNode?> Children(JsonNode? node, string key) => Field(node, key) as JsonArray ?? [];
    private static bool Integral(JsonNode? node, string key, int expected) =>
        Field(node, key) is JsonValue value && value.GetValueKind() == JsonValueKind.Number
        && value.TryGetValue<int>(out var actual) && actual == expected;
    private static string Query(Uri url, string key)
    {
        foreach (var entry in url.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = entry.Split('=', 2);
            if (pair.Length == 2 && pair[0] == key) return WebUtility.UrlDecode(pair[1]);
        }
        return "";
    }
}
