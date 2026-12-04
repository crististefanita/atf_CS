using Atf.Shop.Configuration;
using Atf.Shop.Validation;
using Atf.UI;

namespace Atf.Shop.Flows;

public enum ShopScenario { GuestApi, GuestUi, GuestSingleFlow, NewAccount, ExistingAccount }

internal sealed record ScenarioPolicy(bool Authenticated, bool Api, bool Unified)
{
    public static ScenarioPolicy For(ShopScenario scenario) => scenario switch
    {
        ShopScenario.GuestApi => new(false, true, false),
        ShopScenario.GuestUi => new(false, false, false),
        ShopScenario.GuestSingleFlow => new(false, false, true),
        ShopScenario.NewAccount or ShopScenario.ExistingAccount => new(true, true, false),
        _ => throw new ArgumentOutOfRangeException(nameof(scenario))
    };
}

/// <summary>Composes the same account, catalog and checkout policies under either provider.</summary>
public sealed class ShopJourney(UiActions ui, Uri baseUrl, ShopSettings settings)
{
    private ShopScenario? prepared;
    private ShopEvidence? evidence;

    public async Task PrepareAsync(ShopScenario scenario)
    {
        if (prepared != null) throw new InvalidOperationException("A Shop journey cannot be prepared twice.");
        var policy = ScenarioPolicy.For(scenario);
        evidence = new ShopEvidence(ui, policy.Unified);
        await ui.CaptureTrafficAsync(settings.Api);
        if (policy.Authenticated)
            await new AccountStage(ui, settings, evidence, baseUrl).PrepareAsync(scenario);
        prepared = scenario;
    }

    public async Task PurchaseAsync(ShopScenario scenario)
    {
        if (prepared == null) await PrepareAsync(scenario);
        if (prepared != scenario) throw new InvalidOperationException("Prepared scenario does not match the purchase policy.");
        var current = evidence ?? throw new InvalidOperationException("Prepare the Shop evidence first.");
        var policy = ScenarioPolicy.For(scenario);
        try
        {
            var product = await new CatalogStage(ui, current, settings, policy.Api).PrepareAsync(baseUrl);
            await new CheckoutStage(ui, settings, current, policy, product).CompleteAsync();
            await current.FinishAsync();
        }
        catch (Exception failure)
        {
            await current.InterruptedAsync(failure);
            throw;
        }
    }
}
