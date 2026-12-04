using Atf.Core;
using Atf.Shop.Pages;
using Atf.UI;

namespace Atf.Shop.Validation;

/// <summary>Publishes the staged or unified comparison policy independently of the browser.</summary>
internal sealed class ShopEvidence(UiActions ui, bool unified)
{
    private readonly List<Comparison> accumulated = [];
    private bool terminal;

    public Task<ElementState> ReadyAsync(ShopControl control) =>
        ui.AwaitAsync("Visible " + control.Label, control.Selector, "visible", () => ui.ObserveAsync(control.Selector), state => state.Visible);

    public async Task<List<Comparison>> RenderedAsync(params ShopControl[] controls)
    {
        var rows = new List<Comparison>();
        foreach (var control in controls)
        {
            var actual = await ReadyAsync(control);
            rows.Add(new Comparison("Rendered · " + control.Label, "count >= 1 and area > 0",
                $"count={actual.Count}; area={Math.Round(actual.Width)}x{Math.Round(actual.Height)}",
                actual.Count > 0 && actual.Width > 0 && actual.Height > 0 && actual.Visible));
        }
        return rows;
    }

    public async Task<IReadOnlyList<Comparison>> InteractiveAsync(params ShopControl[] controls)
    {
        var rows = new List<Comparison>();
        foreach (var control in controls)
        {
            var actual = await ui.ObserveAsync(control.Selector);
            rows.Add(new Comparison("Interactive · " + control.Label, "visible and enabled",
                $"visible={actual.Visible}; enabled={actual.Enabled}", actual.Visible && actual.Enabled));
        }
        return rows;
    }

    public async Task CheckpointAsync(string title, IReadOnlyList<Comparison> comparisons, IReadOnlyList<NetworkValidation>? network = null)
    {
        if (!unified)
        {
            await ui.CheckpointAsync(title, "Practice Shop", comparisons, network ?? []);
            return;
        }
        if (network?.Count > 0) throw new InvalidOperationException("The unified purchase owns UI evidence only.");
        accumulated.AddRange(comparisons.Select(row => new Comparison(title + " · " + row.Name, row.Expected, row.Actual, row.Passed)));
        if (comparisons.Any(row => !row.Passed))
        {
            terminal = true;
            await ui.CheckpointAsync("Purchase flow interrupted", "Practice Shop", accumulated.ToArray(), []);
        }
    }

    public async Task FinishAsync()
    {
        if (!unified || terminal) return;
        terminal = true;
        await ui.CheckpointAsync("Complete guest purchase flow", "Practice Shop", accumulated.ToArray(), []);
    }

    public async Task InterruptedAsync(Exception primary)
    {
        if (!unified || terminal || accumulated.Count == 0) return;
        terminal = true;
        accumulated.Add(new Comparison("Purchase completion", "complete journey", "interrupted before completion", false));
        try { await ui.CheckpointAsync("Purchase flow interrupted", "Practice Shop", accumulated.ToArray(), []); }
        catch (Exception secondary) when (secondary != primary) { FailurePreservation.Suppress(primary, secondary); }
    }
}
