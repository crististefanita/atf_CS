using System.Runtime.ExceptionServices;
using System.Text.Json;
using Atf.Api;
using Atf.Core;
using Microsoft.Playwright;

namespace Atf.Playwright;

/// <summary>Reads stored original response bodies through the Chromium protocol.</summary>
internal sealed class PlaywrightTraffic
{
    private static readonly string[] EventNames =
        ["Network.requestWillBeSent", "Network.responseReceived", "Network.loadingFinished", "Network.loadingFailed"];
    private readonly ICDPSession session;
    private readonly TimeSpan timeout;
    private readonly PassiveTraffic capture;
    private ExceptionDispatchInfo? eventFailure;

    private PlaywrightTraffic(ICDPSession session, TrafficJournal journal, TimeSpan timeout)
    {
        this.session = session;
        this.timeout = timeout;
        Journal = journal;
        capture = new PassiveTraffic(journal, async id =>
        {
            var response = await session.SendAsync("Network.getResponseBody", new() { ["requestId"] = id }).WaitAsync(timeout);
            return PassiveTraffic.Body.FromProtocol(response ?? default);
        });
    }

    public TrafficJournal Journal { get; }

    public static async Task<PlaywrightTraffic> StartAsync(ICDPSession session, TrafficJournal journal, TimeSpan timeout)
    {
        var traffic = new PlaywrightTraffic(session, journal, timeout);
        try
        {
            foreach (var name in EventNames) session.Event(name).OnEvent += (_, parameters) => traffic.Accept(name, parameters);
            await session.SendAsync("Network.enable", new()
            {
                ["maxTotalBufferSize"] = 8_388_608,
                ["maxResourceBufferSize"] = JsonEvidence.MaximumBytes,
                ["maxPostDataSize"] = JsonEvidence.MaximumBytes,
                ["enableDurableMessages"] = true
            }).WaitAsync(timeout);
            return traffic;
        }
        catch (Exception failure)
        {
            await FailurePreservation.SuppressReleaseAsync(failure, () => new ValueTask(traffic.DetachAsync()));
            throw;
        }
    }

    public async Task FlushAsync()
    {
        Volatile.Read(ref eventFailure)?.Throw();
        await capture.FlushAsync();
        Volatile.Read(ref eventFailure)?.Throw();
    }

    public Task DetachAsync() => session.DetachAsync().WaitAsync(timeout);

    private void Accept(string name, JsonElement? parameters)
    {
        if (parameters is not JsonElement payload || Volatile.Read(ref eventFailure) is not null) return;
        try
        {
            capture.Accept(name, payload);
            if (name == "Network.loadingFinished" && payload.ValueKind == JsonValueKind.Object
                && payload.TryGetProperty("requestId", out var id) && id.ValueKind == JsonValueKind.String)
                _ = ObserveMutationAsync(id.GetString()!);
        }
        catch (Exception failure) { RecordFailure(failure); }
    }

    private async Task ObserveMutationAsync(string id)
    {
        try { await capture.ObserveCompletedMutationAsync(id); }
        catch (Exception failure) { RecordFailure(failure); }
    }

    private void RecordFailure(Exception failure) =>
        Interlocked.CompareExchange(ref eventFailure, ExceptionDispatchInfo.Capture(failure), null);
}
