using System.Globalization;

namespace Atf.Shop.Configuration;

public sealed record Guest(string Email, string FirstName, string LastName);
public sealed record Billing(string Country, string PostalCode, string HouseNumber, string Street, string City, string State);

/// <summary>Project-relative Shop inputs separated from reusable runner configuration.</summary>
public sealed record ShopSettings(Uri Api, string Product, int Quantity, string PaymentMethod, Guest Guest, Billing Billing, string AccountFile)
{
    public static ShopSettings Load(string projectRoot)
    {
        var root = Path.GetFullPath(projectRoot);
        var settings = ShopProperties.Read(Path.Combine(root, "config", "practice-shop.properties"));
        string Value(string key) => ShopProperties.Require(settings, "shop." + key);
        string Override(string name, string key) => Environment.GetEnvironmentVariable(name)?.Trim() ?? Value(key);
        if (!Uri.TryCreate(Override("ATF_SHOP_API_URL", "api.url"), UriKind.Absolute, out var api) || api.Scheme != Uri.UriSchemeHttps
            || api.UserInfo.Length != 0 || api.Query.Length != 0 || api.Fragment.Length != 0 || api.AbsolutePath != "/")
            throw new InvalidDataException("Shop API must be a credential-free HTTPS origin.");
        if (!int.TryParse(Value("quantity"), NumberStyles.None, CultureInfo.InvariantCulture, out var quantity) || quantity is < 1 or > 99)
            throw new InvalidDataException("Shop quantity must be an integer from 1 through 99.");
        var payment = Value("payment.method");
        if (!payment.Equals("Cash on Delivery", StringComparison.Ordinal))
            throw new InvalidDataException("Use the configured Cash on Delivery demo payment method.");
        var account = Override("ATF_SHOP_ACCOUNT_FILE", "account.file");
        if (Path.IsPathRooted(account) || account.Split(['/', '\\']).Any(part => part is "." or ".." or ""))
            throw new InvalidDataException("Shop account file must use a relative project path without traversal.");
        var accountPath = Path.GetFullPath(account, root);
        var product = Override("ATF_SHOP_PRODUCT_NAME", "product.name");
        if (string.IsNullOrWhiteSpace(product)) throw new InvalidDataException("Shop product name must contain text.");
        return new ShopSettings(api, product, quantity, payment,
            new Guest(Value("guest.email"), Value("guest.firstName"), Value("guest.lastName")),
            new Billing(Value("billing.country"), Value("billing.postalCode"), Value("billing.houseNumber"),
                Value("billing.street"), Value("billing.city"), Value("billing.state")), accountPath);
    }
}

internal static class ShopProperties
{
    public static IReadOnlyDictionary<string, string> Read(string path)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var original in File.ReadLines(path))
        {
            var line = original.Trim();
            if (line.Length == 0 || line.StartsWith('#') || line.StartsWith('!')) continue;
            var separator = line.IndexOf('=');
            if (separator <= 0 || !values.TryAdd(line[..separator].Trim(), line[(separator + 1)..].Trim()))
                throw new InvalidDataException("Shop settings require unique key=value declarations.");
        }
        return values;
    }

    public static string Require(IReadOnlyDictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidDataException("Missing Shop setting " + key + ".");
}
