using Atf.Core;
using Atf.UI;

namespace Atf.Shop.Services;

/// <summary>Matches traffic from the action's request-start fence and refuses a repeated mutation.</summary>
internal sealed class ShopBrowserApi(UiActions ui, bool includeDiagnostics)
{
    public async Task<NetworkExchange> AwaitAsync(long after, Func<NetworkExchange, bool> matches, string description)
    {
        try
        {
            var observations = await ui.AwaitAsync("Browser API · " + description, "captured API traffic",
                "one matching exchange", () => ui.TrafficSinceAsync(after), rows => rows.Any(matches));
            return observations.Last(matches);
        }
        catch (BusinessComparisonException failedWait) when (includeDiagnostics)
        {
            await CaptureDiagnosticAsync(after, failedWait);
            throw;
        }
    }

    public async Task<NetworkExchange> SingleMutationAsync(long after, Func<NetworkExchange, bool> matches, string description)
    {
        var exchange = await AwaitAsync(after, matches, description);
        var count = (await ui.TrafficSinceAsync(after)).Count(matches);
        if (count != 1)
            throw new BusinessComparisonException($"{description}: expected one observed mutation, found {count}.");
        return exchange;
    }

    public static bool Route(NetworkExchange exchange, string method, string path) =>
        exchange.Method.Equals(method, StringComparison.Ordinal) && exchange.Url.AbsolutePath.Equals(path, StringComparison.Ordinal);

    private async Task CaptureDiagnosticAsync(long after, Exception primary)
    {
        try
        {
            var diagnostics = await ui.TrafficDiagnosticsSinceAsync(after);
            var summary = diagnostics.Select(row => row.Method + "/" + row.Reason).Distinct().Take(8).ToArray();
            if (summary.Length > 0)
                FailurePreservation.Suppress(primary, new InvalidOperationException("Passive capture source diagnostics: " + string.Join(", ", summary)));
        }
        catch (Exception)
        {
            FailurePreservation.Suppress(primary, new InvalidOperationException("Passive capture source diagnostics unavailable."));
        }
    }
}
