using Atf.Governance.Policy;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Atf.Governance.Evidence;

/// <summary>Compares the ordered business evidence of two independently qualified providers.</summary>
public static partial class EngineRunParity
{
    public static IReadOnlyList<Finding> Inspect(string playwrightDirectory, string playwrightTrx,
        string seleniumDirectory, string seleniumTrx)
    {
        Dictionary<string, string[]> playwright = new(StringComparer.Ordinal);
        Dictionary<string, string[]> selenium = new(StringComparer.Ordinal);
        var findings = NativeRunEvidence.Inspect("playwright", playwrightDirectory, playwrightTrx,
            audit => playwright = Project(audit)).Concat(
            NativeRunEvidence.Inspect("selenium", seleniumDirectory, seleniumTrx,
                audit => selenium = Project(audit))).ToList();
        if (findings.Count != 0) return findings;

        if (!ExecutionSource.Equivalent(playwrightDirectory, seleniumDirectory))
            findings.Add(new("REPORT-SOURCE", "source-inputs.json", "Provider runs have different execution inputs",
                "Qualify both providers with the same committed source and materialized runtime"));
        foreach (var method in TestInventoryRules.ShopMethods)
            if (!playwright[method].SequenceEqual(selenium[method], StringComparer.Ordinal))
                findings.Add(new("RUN-PARITY", "audit.json", $"Providers recorded different ordered evidence for {method}",
                    "Compare named actions, checkpoints and HTTP operations using the original provider reports"));
        return findings;
    }

    private static Dictionary<string, string[]> Project(JsonElement audit) =>
        audit.GetProperty("cases").EnumerateArray().ToDictionary(
            scenario => scenario.GetProperty("method").GetString()!,
            scenario => scenario.GetProperty("events").EnumerateArray().Select(Step).ToArray(),
            StringComparer.Ordinal);

    private static string Step(JsonElement step) => JsonSerializer.Serialize(new
    {
        Phase = step.GetProperty("phase").GetString(),
        Kind = step.GetProperty("kind").GetString(),
        Title = step.GetProperty("title").GetString(),
        Target = step.GetProperty("target").GetString(),
        Comparisons = ComparisonContract(step),
        Exchanges = step.GetProperty("exchanges").EnumerateArray().Select(exchange => new
        {
            Method = exchange.GetProperty("method").GetString(),
            Route = Route(exchange.GetProperty("url").GetString()!),
            Status = exchange.GetProperty("status").GetInt32(),
            Comparisons = ComparisonContract(exchange)
        }).ToArray()
    });

    private static IEnumerable<ComparisonSignature> ComparisonContract(JsonElement evidence) =>
        evidence.GetProperty("comparisons").EnumerateArray().Select(row =>
        {
            var name = row.GetProperty("name").GetString()!;
            var expected = row.GetProperty("expected").GetString()!;
            if (name == "UI/API invoice correlation" && Invoice().IsMatch(expected)) expected = "{invoice}";
            return new ComparisonSignature(name, ResourceId().Replace(expected, "{id}"));
        }).ToArray();

    private static string Route(string value)
    {
        var segments = new Uri(value, UriKind.Absolute).AbsolutePath.TrimEnd('/').Split('/');
        for (int index = 1; index < segments.Length; index++)
            if ((segments[index - 1] is "carts" or "products") && IsResourceId(segments[index]))
                segments[index] = "{id}";
        return string.Join('/', segments);
    }

    private static bool IsResourceId(string segment) => Guid.TryParseExact(segment, "D", out _)
        || (segment.Length == 26 && ResourceId().IsMatch(segment));

    private sealed record ComparisonSignature(string Name, string Expected);

    [GeneratedRegex(@"\b(?:[0-9A-HJKMNP-TV-Z]{26}|[0-9A-F]{8}(?:-[0-9A-F]{4}){3}-[0-9A-F]{12})\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ResourceId();

    [GeneratedRegex(@"\AINV-[0-9]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex Invoice();
}
