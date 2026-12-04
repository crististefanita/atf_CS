using Atf.Core;
using Atf.Shop.Configuration;
using Atf.Shop.Pages;
using Atf.Shop.Services;
using Atf.Shop.Validation;
using Atf.ShopContracts;
using Atf.UI;

namespace Atf.Shop.Flows;

internal sealed class AccountStage(UiActions ui, ShopSettings settings, ShopEvidence evidence, Uri baseUrl)
{
    private const string AccountHeadingText = "My account";
    private readonly ShopBrowserApi browserApi = new(ui, includeDiagnostics: true);

    public async Task PrepareAsync(ShopScenario scenario)
    {
        var account = scenario == ShopScenario.NewAccount ? ShopCredentials.Synthetic() : ShopCredentials.Load(settings.AccountFile);
        if (scenario == ShopScenario.NewAccount) await RegisterAsync(account);
        else await ui.OpenAsync(new Uri(baseUrl, "/auth/login"));
        await evidence.CheckpointAsync("Customer sign-in controls are ready",
            await evidence.RenderedAsync(ShopControl.LoginEmail, ShopControl.LoginPassword, ShopControl.LoginSubmit));
        await FillAsync(ShopControl.LoginEmail, account.Email);
        await FillAsync(ShopControl.LoginPassword, account.Password);
        var fence = await ui.TrafficMarkerAsync();
        await ui.ClickAsync("Submit credentials once", ShopControl.LoginSubmit.Selector);
        var login = await browserApi.SingleMutationAsync(fence, row => ShopBrowserApi.Route(row, "POST", "/users/login"), "account login");
        var original = ShopApiRules.Login(login);
        if (login.Status != 200)
        {
            var rejection = new BusinessComparisonException($"Original login request returned HTTP {login.Status}.");
            await RetainFailureAsync("Customer sign-in is rejected",
                async () => [Heading(await ui.ObserveAsync(ShopControl.Account.Selector))], original, rejection);
            throw rejection;
        }
        var heading = await RequireAccountPageAsync(original);
        await evidence.CheckpointAsync("Customer session is confirmed", [Heading(heading)], [original]);
    }

    private async Task<ElementState> RequireAccountPageAsync(NetworkValidation original)
    {
        var observed = ElementState.Absent;
        try
        {
            return await ui.AwaitAsync("Account page is displayed", ShopControl.Account.Selector,
                "Visible account heading My account", async () =>
                    observed = await ui.ObserveAsync(ShopControl.Account.Selector), IsAccountReady);
        }
        catch (Exception primary)
        {
            await RetainFailureAsync("Customer session did not become ready",
                () => Task.FromResult<IReadOnlyList<Comparison>>([Heading(observed)]), original, primary);
            throw;
        }
    }

    private async Task RegisterAsync(ShopCredentials account)
    {
        await ui.OpenAsync(new Uri(baseUrl, "/auth/register"));
        await evidence.ReadyAsync(ShopControl.RegisterFirst);
        await FillAsync(ShopControl.RegisterFirst, account.FirstName);
        await FillAsync(ShopControl.RegisterLast, account.LastName);
        await FillAsync(ShopControl.RegisterDob, "1990-01-15");
        await ui.SelectAsync("Select registration country", ShopControl.RegisterCountry.Selector, settings.Billing.Country);
        await FillAsync(ShopControl.RegisterPostal, settings.Billing.PostalCode);
        await FillAsync(ShopControl.RegisterHouse, settings.Billing.HouseNumber);
        await ui.AwaitAsync("Registration address lookup populates fields", "registration address", "nonempty street, city and state", async () =>
        {
            var street = await ui.ObserveAsync(ShopControl.RegisterStreet.Selector);
            var city = await ui.ObserveAsync(ShopControl.RegisterCity.Selector);
            var state = await ui.ObserveAsync(ShopControl.RegisterState.Selector);
            return !string.IsNullOrWhiteSpace(street.Value) && !string.IsNullOrWhiteSpace(city.Value) && !string.IsNullOrWhiteSpace(state.Value);
        }, populated => populated);
        await FillAsync(ShopControl.RegisterStreet, settings.Billing.Street);
        await FillAsync(ShopControl.RegisterCity, settings.Billing.City);
        await FillAsync(ShopControl.RegisterState, settings.Billing.State);
        await FillAsync(ShopControl.RegisterPhone, "2025550108");
        await FillAsync(ShopControl.RegisterEmail, account.Email);
        await FillAsync(ShopControl.RegisterPassword, account.Password);
        var fence = await ui.TrafficMarkerAsync();
        await ui.ClickAsync("Submit registration once", ShopControl.RegisterSubmit.Selector);
        var registration = await browserApi.SingleMutationAsync(fence, row => ShopBrowserApi.Route(row, "POST", "/users/register"), "new account registration");
        var original = ShopApiRules.Registration(registration);
        await TransitionAsync(() => ui.ExpectPathPrefixAsync("Registration returns to sign in", "/auth/login"),
            "Registration did not reach sign in", SignInFormAsync, original);
        await evidence.CheckpointAsync("A new synthetic account is registered",
            await evidence.RenderedAsync(ShopControl.LoginEmail, ShopControl.LoginPassword, ShopControl.LoginSubmit), [original]);
    }

    private async Task TransitionAsync(Func<Task> expectedUi, string title,
        Func<Task<IReadOnlyList<Comparison>>> observations, NetworkValidation original)
    {
        try { await expectedUi(); }
        catch (Exception primary)
        {
            await RetainFailureAsync(title, observations, original, primary);
            throw;
        }
    }

    private async Task RetainFailureAsync(string title, Func<Task<IReadOnlyList<Comparison>>> observations,
        NetworkValidation original, Exception primary)
    {
        try { await evidence.CheckpointAsync(title, await observations(), [original]); }
        catch (Exception secondary) when (secondary != primary) { FailurePreservation.Suppress(primary, secondary); }
    }

    private static bool IsAccountReady(ElementState state) => state.Visible && state.Text == AccountHeadingText;

    private static Comparison Heading(ElementState state) =>
        new("Account heading", AccountHeadingText, state.Text, IsAccountReady(state));

    private async Task<IReadOnlyList<Comparison>> SignInFormAsync()
    {
        var state = await ui.ObserveAsync(ShopControl.LoginSubmit.Selector);
        return [new Comparison("Sign-in form", "visible and enabled", $"visible={state.Visible}; enabled={state.Enabled}", state.Visible && state.Enabled)];
    }

    private Task FillAsync(ShopControl control, string value) =>
        ui.FillAsync("Enter " + control.Label + " securely", control.Selector, value);
}
