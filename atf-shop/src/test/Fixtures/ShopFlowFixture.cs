using Atf.Api;
using Atf.Core;
using Atf.Shop.Configuration;
using Atf.Shop.Pages;
using Atf.UI;

namespace Atf.Shop.Checks.Fixtures;

internal sealed class ShopFlowFixture : IUiEngine, IUiAuditSink
{
    public static Uri UiOrigin { get; } = new("https://ui.example.invalid");
    public string Description => "Component port";
    public List<UiAuditEvent> Events { get; } = [];
    public IReadOnlyList<NetworkExchange> Rows { get; init; } = [];
    public IReadOnlyList<string> AccountHeadings { get; init; } = ["Login"];
    public IReadOnlyDictionary<string, ElementState> Observations { get; init; } = new Dictionary<string, ElementState>();
    public int CaptureCalls { get; private set; }
    public int Clicks { get; private set; }
    public Uri? ClickDestination { get; init; }
    public int AccountHeadingReads { get; private set; }
    public int OrderConfirmationReads { get; private set; }

    public UiActions Actions(TimeSpan? timeout = null) => new(this, this, timeout ?? TimeSpan.FromSeconds(1));
    public Task NavigateAsync(Uri url) => Task.CompletedTask;
    public Task ClickAsync(string selector) { Clicks++; return Task.CompletedTask; }
    public Task FillAsync(string selector, string value) => Task.CompletedTask;
    public Task<string> TextAsync(string selector) => Task.FromResult("Login");
    public Task<Uri> CurrentUrlAsync() => Task.FromResult(Clicks > 0 && ClickDestination is { } destination
        ? destination : new Uri(UiOrigin, "/auth/login"));
    public Task<byte[]> ScreenshotAsync() => Task.FromResult<byte[]>([]);
    public Task<ElementState> ObserveAsync(string selector)
    {
        if (Observations.TryGetValue(selector, out var state)) return Task.FromResult(state);
        if (selector == ShopControl.Confirmation.Selector) OrderConfirmationReads++;
        var text = selector == ShopControl.Account.Selector ? AccountHeadings[Math.Min(AccountHeadingReads++, AccountHeadings.Count - 1)] : "";
        return Task.FromResult(new ElementState(text, "", "", "", "block", "visible", true, true, 1, 100, 20));
    }
    public Task CaptureTrafficAsync(Uri origin) { CaptureCalls++; return Task.CompletedTask; }
    public Task<long> TrafficMarkerAsync() => Task.FromResult(0L);
    public Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => Task.FromResult(Rows);
    public Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker) =>
        Task.FromResult<IReadOnlyList<TrafficJournal.Diagnostic>>([new(1, "POST", "network-loading-failed")]);

    public Task AcceptAsync(UiAuditEvent observation) { Events.Add(observation); return Task.CompletedTask; }
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public static ShopSettings Settings(string account) => new(new Uri("https://api.example.invalid"), "Pliers", 2,
        "Cash on Delivery", new Guest("fixture@example.test", "Fixture", "Customer"),
        new Billing("United States", "90210", "1", "Fixture Street", "Fixture City", "CA"), account);
}
