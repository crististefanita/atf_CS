using System.Globalization;
using System.Text.RegularExpressions;

namespace Atf.Shop.Validation;

/// <summary>Independent cart amount and invoice oracles.</summary>
public sealed partial record OrderExpectation
{
    public decimal UnitPrice { get; }
    public int Quantity { get; }
    public decimal Total => UnitPrice * Quantity;

    public OrderExpectation(decimal unitPrice, int quantity)
    {
        if (unitPrice <= 0 || decimal.Round(unitPrice, 2) != unitPrice || quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Order price and quantity must be positive with an exact cent amount.");
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public static OrderExpectation FromUi(string? price, int quantity)
    {
        var value = price?.Trim() ?? "";
        if (!DecimalPattern().IsMatch(value) || !decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var parsed))
            throw new InvalidDataException("Shop price must be an ungrouped decimal.");
        return new OrderExpectation(parsed, quantity);
    }

    public static bool Money(string? actual, decimal expected)
    {
        var value = actual?.Trim() ?? "";
        return value.StartsWith('$') && DecimalPattern().IsMatch(value[1..])
            && decimal.TryParse(value.AsSpan(1), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount)
            && amount == expected;
    }

    public static string Invoice(string? confirmation)
    {
        var matches = InvoiceToken().Matches(confirmation ?? "");
        if (matches.Count != 1) return "";
        var token = matches[0].Value.TrimEnd('.', ',', ';', ':', '!', '?');
        return CompleteInvoice().IsMatch(token) ? token : "";
    }

    public static string Amount(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);

    [GeneratedRegex(@"^[0-9]+(?:\.[0-9]{1,2})?$", RegexOptions.CultureInvariant)]
    private static partial Regex DecimalPattern();

    [GeneratedRegex(@"(?<![\p{L}\p{N}_-])INV-\S+", RegexOptions.CultureInvariant)]
    private static partial Regex InvoiceToken();

    [GeneratedRegex(@"^INV-[\p{L}\p{N}_-]+$", RegexOptions.CultureInvariant)]
    private static partial Regex CompleteInvoice();
}
