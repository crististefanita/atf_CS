namespace Atf.Core;

/// <summary>Comparisons belong to the exact observed exchange.</summary>
public sealed class NetworkValidation
{
    public NetworkValidation(NetworkExchange exchange, IReadOnlyList<Comparison> comparisons)
        : this("API exchange", exchange, comparisons)
    {
    }

    public NetworkValidation(string name, NetworkExchange exchange, IReadOnlyList<Comparison> comparisons)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(exchange);
        ArgumentNullException.ThrowIfNull(comparisons);
        if (comparisons.Count == 0) throw new ArgumentException("An API validation requires explicit comparisons.", nameof(comparisons));

        Name = name;
        Exchange = exchange;
        var owned = new List<Comparison>(comparisons);
        if (!exchange.ResponseCaptured) owned.Add(Unavailable("response"));
        if (!exchange.RequestCaptured) owned.Add(Unavailable("request"));
        Comparisons = owned.AsReadOnly();
    }

    public string Name { get; }
    public NetworkExchange Exchange { get; }
    public IReadOnlyList<Comparison> Comparisons { get; }
    public bool Passed => Comparisons.All(comparison => comparison.Passed);

    private static Comparison Unavailable(string part) =>
        new($"API {part} capture", $"complete original {part} body", "original body unavailable", false);
}
