using System.Text.Json;
using Atf.Api;
using Atf.Core;
using Atf.UI;
using Microsoft.Playwright;
using ElementState = Atf.Core.ElementState;
namespace Atf.Playwright;

internal sealed class PlaywrightEngine(IPlaywright runtime, IBrowser browser, IBrowserContext context, IPage page,
    TimeSpan? protocolTimeout = null) : IUiEngine
{
    private readonly TimeSpan protocolBudget = protocolTimeout ?? TimeSpan.FromSeconds(30);
    private bool closed;
    private PlaywrightTraffic? traffic;
    private ICDPSession? eventPump;
    public string Description => "Chromium " + browser.Version;
    public async Task NavigateAsync(Uri url) => _ = await page.GotoAsync(url.ToString(), new() { WaitUntil = WaitUntilState.DOMContentLoaded });
    public Task ClickAsync(string css) => page.Locator(css).First.ClickAsync();
    public Task FillAsync(string css, string value) => page.Locator(css).First.FillAsync(value);
    public async Task<string> TextAsync(string css) { var item = page.Locator(css).First; await item.WaitForAsync(); return (await item.InnerTextAsync()).Trim(); }
    public Task SelectAsync(string selector, string label) =>
        page.Locator(selector).First.SelectOptionAsync(new SelectOptionValue { Label = label });

    public async Task<ElementState> ObserveAsync(string selector)
    {
        try { return DomSnapshot.Read(await page.EvaluateAsync<JsonElement>(DomSnapshot.Script, selector)); }
        catch (PlaywrightException failure) when (failure.Message.Contains(
            "Execution context was destroyed, most likely because of a navigation", StringComparison.Ordinal))
        {
            return ElementState.Absent;
        }
    }

    public async Task CaptureTrafficAsync(Uri origin)
    {
        if (traffic is not null) throw new InvalidOperationException("Traffic capture is already active.");
        var journal = new TrafficJournal(origin, 128);
        var session = await context.NewCDPSessionAsync(page).WaitAsync(protocolBudget);
        var capture = await PlaywrightTraffic.StartAsync(session, journal, protocolBudget);
        ICDPSession? pump = null;
        try
        {
            pump = await browser.NewBrowserCDPSessionAsync().WaitAsync(protocolBudget);
            await PumpEventsAsync(pump);
        }
        catch (Exception failure)
        {
            await FailurePreservation.SuppressReleaseAsync(failure,
                () => pump is null ? ValueTask.CompletedTask : new ValueTask(pump.DetachAsync().WaitAsync(protocolBudget)),
                () => new ValueTask(capture.DetachAsync()));
            throw;
        }
        eventPump = pump;
        traffic = capture;
    }

    public async Task<long> TrafficMarkerAsync() => (await ObserveTrafficAsync()).Marker();

    public async Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) =>
        (await ObserveTrafficAsync()).Since(marker);

    public async Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker) =>
        (await ObserveTrafficAsync()).DiagnosticsSince(marker);

    private async Task<TrafficJournal> ObserveTrafficAsync()
    {
        var capture = Traffic;
        await PumpEventsAsync();
        await capture.FlushAsync();
        return capture.Journal;
    }

    private PlaywrightTraffic Traffic => traffic ?? throw new InvalidOperationException("Traffic capture is not active.");

    private Task PumpEventsAsync() =>
        PumpEventsAsync(eventPump ?? throw new InvalidOperationException("Traffic capture is not active."));

    private Task PumpEventsAsync(ICDPSession pump) =>
        pump.SendAsync("Browser.getVersion").WaitAsync(protocolBudget);

    public async Task<Uri> CurrentUrlAsync()
    {
        if (traffic is not null) await PumpEventsAsync();
        return new Uri(page.Url);
    }
    public Task<byte[]> ScreenshotAsync() => page.ScreenshotAsync(new() { FullPage = false });
    public async ValueTask DisposeAsync()
    {
        if (closed) return;
        closed = true;
        await FailurePreservation.ReleaseAsync(
            () => traffic is null ? ValueTask.CompletedTask : new ValueTask(traffic.DetachAsync()),
            () => eventPump is null ? ValueTask.CompletedTask : new ValueTask(eventPump.DetachAsync().WaitAsync(protocolBudget)),
            () => new ValueTask(context.CloseAsync()),
            () => new ValueTask(browser.CloseAsync()),
            () => { runtime.Dispose(); return ValueTask.CompletedTask; });
    }
}
