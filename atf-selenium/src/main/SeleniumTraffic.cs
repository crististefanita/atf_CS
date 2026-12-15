using System.Text.Json;
using Atf.Api;
using Atf.Core;

namespace Atf.Selenium;

internal sealed class SeleniumTraffic
{
    private readonly TrafficJournal journal;
    private readonly PassiveTraffic capture;
    private readonly Func<IReadOnlyList<string>> readLogs;

    public SeleniumTraffic(Uri origin, Func<string, Dictionary<string, object?>, object?> protocol,
        Func<IReadOnlyList<string>> readLogs)
    {
        journal = new TrafficJournal(origin, 128);
        this.readLogs = readLogs;
        capture = new PassiveTraffic(journal, id =>
        {
            var response = JsonSerializer.SerializeToElement(protocol("Network.getResponseBody", new() { ["requestId"] = id }));
            return Task.FromResult(PassiveTraffic.Body.FromProtocol(response));
        });
        protocol("Network.enable", new()
        {
            ["maxTotalBufferSize"] = 8_388_608,
            ["maxResourceBufferSize"] = JsonEvidence.MaximumBytes,
            ["maxPostDataSize"] = JsonEvidence.MaximumBytes,
            ["enableDurableMessages"] = true
        });
        try { readLogs(); }
        catch (Exception failure)
        {
            try { protocol("Network.disable", new()); }
            catch (Exception cleanup) { FailurePreservation.Suppress(failure, cleanup); }
            throw;
        }
    }

    public async Task<long> MarkerAsync()
    {
        await DrainAsync();
        return journal.Marker();
    }

    public async Task<IReadOnlyList<NetworkExchange>> SinceAsync(long marker)
    {
        await DrainAsync();
        return journal.Since(marker);
    }

    public async Task<IReadOnlyList<TrafficJournal.Diagnostic>> DiagnosticsSinceAsync(long marker)
    {
        await DrainAsync();
        return journal.DiagnosticsSince(marker);
    }

    private async Task DrainAsync()
    {
        foreach (var raw in readLogs())
        {
            using var document = JsonDocument.Parse(raw);
            if (document.RootElement.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.Object
                && message.TryGetProperty("method", out var method)
                && method.ValueKind == JsonValueKind.String
                && message.TryGetProperty("params", out var parameters))
                capture.Accept(method.GetString()!, parameters);
        }
        await capture.FlushAsync();
    }
}
