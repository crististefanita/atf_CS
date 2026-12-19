using Atf.Core;
using Atf.Shop.Configuration;
using Atf.Shop.Pages;
using Atf.Shop.Validation;
using Atf.ShopContracts;
using Atf.UI;
using Atf.UI.Api;
using System.Globalization;

namespace Atf.Shop.Flows;

internal sealed class CheckoutStage(UiActions ui, ShopSettings settings, ShopEvidence evidence,
    ScenarioPolicy policy, CatalogStage.PreparedProduct product)
{
    private readonly BrowserApi browserApi = new(ui, policy.Api);

    public async Task CompleteAsync()
    {
        var cartId = await CartAsync();
        await IdentityAsync();
        await BillingAsync();
        await PaymentAsync();
        await OrderAsync(cartId);
    }

    private async Task<string> CartAsync()
    {
        var added = await browserApi.SingleMutationAsync(product.AdditionFence,
            row => row.Method == "POST" && row.Url.AbsolutePath.StartsWith("/carts/", StringComparison.Ordinal)
                && row.Url.Segments.Length == 3 && !row.Url.AbsolutePath.EndsWith('/'), "add configured cart item");
        var cartId = added.Url.Segments[^1];
        await ui.ClickAsync("Open application cart", ShopControl.CartLink.Selector);
        var line = await evidence.ReadyAsync(ShopControl.CartProduct);
        var rows = await evidence.RenderedAsync(ShopControl.CartProduct, ShopControl.CartQuantity, ShopControl.CartProceed);
        rows.AddRange(await evidence.InteractiveAsync(ShopControl.CartQuantity, ShopControl.CartProceed));
        rows.Add(new Comparison("Cart product", settings.Product, line.Text, line.Text.Contains(settings.Product, StringComparison.Ordinal)));
        rows.Add(Comparison.Text("Cart quantity", settings.Quantity.ToString(CultureInfo.InvariantCulture),
            (await ui.ObserveAsync(ShopControl.CartQuantity.Selector)).Value));
        rows.Add(await MoneyAsync("Cart unit price", ShopControl.CartPrice, product.Expected.UnitPrice));
        rows.Add(await MoneyAsync("Cart line total", ShopControl.LineTotal, product.Expected.Total));
        rows.Add(await MoneyAsync("Cart total", ShopControl.CartTotal, product.Expected.Total));
        IReadOnlyList<NetworkValidation> network = [];
        if (policy.Api)
        {
            var state = await browserApi.AwaitAsync(product.AdditionFence, row => BrowserApi.Route(row, "GET", "/carts/" + cartId), "cart state");
            network = [ShopApiRules.CartAddition(added, product.Id, settings.Quantity), ShopApiRules.CartState(state, product.Id, settings.Quantity)];
        }
        await evidence.CheckpointAsync("Cart contains the configured product and quantity", rows, network);
        await ui.ClickAsync("Proceed from cart", ShopControl.CartProceed.Selector);
        return cartId;
    }

    private async Task IdentityAsync()
    {
        if (policy.Authenticated)
        {
            // The address form is already mounted. Let it hydrate before step entry can start a second load.
            var postalCode = ShopControl.PostalCode.Selector;
            await ui.AwaitAsync("Saved billing address is populated", postalCode, "nonempty saved postal code",
                () => ui.ObserveAsync(postalCode), field => !string.IsNullOrWhiteSpace(field.Value));
            var authenticated = await evidence.RenderedAsync(ShopControl.AuthenticatedProceed);
            authenticated.AddRange(await evidence.InteractiveAsync(ShopControl.AuthenticatedProceed));
            await evidence.CheckpointAsync("Authenticated checkout is ready", authenticated);
            await ui.ClickAsync("Proceed as the authenticated customer", ShopControl.AuthenticatedProceed.Selector);
            return;
        }
        await evidence.ReadyAsync(ShopControl.GuestTab);
        await ui.ClickAsync("Choose guest checkout", ShopControl.GuestTab.Selector);
        await FillAsync(ShopControl.GuestEmail, settings.Guest.Email);
        await FillAsync(ShopControl.GuestFirst, settings.Guest.FirstName);
        await FillAsync(ShopControl.GuestLast, settings.Guest.LastName);
        var controls = new[] { ShopControl.GuestEmail, ShopControl.GuestFirst, ShopControl.GuestLast, ShopControl.GuestSubmit };
        var rows = await evidence.RenderedAsync([ShopControl.GuestTab, .. controls]);
        rows.AddRange(await evidence.InteractiveAsync(controls));
        rows.Add(await ValueAsync("Guest email", ShopControl.GuestEmail, settings.Guest.Email));
        rows.Add(await ValueAsync("Guest first name", ShopControl.GuestFirst, settings.Guest.FirstName));
        rows.Add(await ValueAsync("Guest last name", ShopControl.GuestLast, settings.Guest.LastName));
        await evidence.CheckpointAsync("Guest identity is complete", rows);
        await ui.ClickAsync("Submit guest identity once", ShopControl.GuestSubmit.Selector);
        await evidence.ReadyAsync(ShopControl.GuestProceed);
        await ui.ClickAsync("Proceed as the configured guest", ShopControl.GuestProceed.Selector);
    }

    private async Task BillingAsync()
    {
        await evidence.ReadyAsync(ShopControl.Country);
        var fence = await ui.TrafficMarkerAsync();
        await ui.SelectAsync("Select billing country", ShopControl.Country.Selector, settings.Billing.Country);
        await FillAsync(ShopControl.PostalCode, settings.Billing.PostalCode);
        await FillAsync(ShopControl.HouseNumber, settings.Billing.HouseNumber);
        await browserApi.AwaitAsync(fence, row => row.Url.AbsolutePath == "/postcode-lookup" && row.Status == 200,
            "billing address settlement");
        await ui.AwaitAsync("Billing address lookup populates fields", "billing address", "nonempty street, city and state", async () =>
        {
            var street = await ui.ObserveAsync(ShopControl.Street.Selector);
            var city = await ui.ObserveAsync(ShopControl.City.Selector);
            var state = await ui.ObserveAsync(ShopControl.State.Selector);
            return !string.IsNullOrWhiteSpace(street.Value) && !string.IsNullOrWhiteSpace(city.Value) && !string.IsNullOrWhiteSpace(state.Value);
        }, populated => populated);
        await FillAsync(ShopControl.Street, settings.Billing.Street);
        await FillAsync(ShopControl.City, settings.Billing.City);
        await FillAsync(ShopControl.State, settings.Billing.State);
        var controls = new[] { ShopControl.Country, ShopControl.PostalCode, ShopControl.HouseNumber, ShopControl.Street,
            ShopControl.City, ShopControl.State, ShopControl.BillingProceed };
        var rows = await evidence.RenderedAsync(controls);
        rows.AddRange(await evidence.InteractiveAsync(controls));
        rows.Add(Comparison.Text("Billing country", settings.Billing.Country, (await ui.ObserveAsync(ShopControl.Country.Selector)).SelectedText));
        rows.Add(await ValueAsync("Billing postal code", ShopControl.PostalCode, settings.Billing.PostalCode));
        rows.Add(await ValueAsync("Billing house number", ShopControl.HouseNumber, settings.Billing.HouseNumber));
        rows.Add(await ValueAsync("Billing street", ShopControl.Street, settings.Billing.Street));
        rows.Add(await ValueAsync("Billing city", ShopControl.City, settings.Billing.City));
        rows.Add(await ValueAsync("Billing state", ShopControl.State, settings.Billing.State));
        await evidence.CheckpointAsync("Billing address is complete", rows);
        await ui.ClickAsync("Proceed to demo payment", ShopControl.BillingProceed.Selector);
    }

    private async Task PaymentAsync()
    {
        await evidence.ReadyAsync(ShopControl.PaymentMethod);
        await ui.SelectAsync("Choose configured demo payment", ShopControl.PaymentMethod.Selector, settings.PaymentMethod);
        var rows = await evidence.RenderedAsync(ShopControl.PaymentMethod, ShopControl.PaymentCheck);
        rows.AddRange(await evidence.InteractiveAsync(ShopControl.PaymentMethod, ShopControl.PaymentCheck));
        rows.Add(Comparison.Text("Payment method", settings.PaymentMethod, (await ui.ObserveAsync(ShopControl.PaymentMethod.Selector)).SelectedText));
        await evidence.CheckpointAsync("Configured payment method is selected", rows);
        var fence = await ui.TrafficMarkerAsync();
        await ui.ClickAsync("Check configured demo payment once", ShopControl.PaymentCheck.Selector);
        const string expected = "Payment was successful";
        var status = await ui.AwaitAsync("Payment acceptance is displayed", ShopControl.PaymentSuccess.Selector, expected,
            () => ui.ObserveAsync(ShopControl.PaymentSuccess.Selector), state => state.Visible && state.Text.Contains(expected, StringComparison.Ordinal));
        rows = await evidence.RenderedAsync(ShopControl.PaymentSuccess);
        rows.Add(new Comparison("Payment check", expected, status.Text, status.Text.Contains(expected, StringComparison.Ordinal)));
        IReadOnlyList<NetworkValidation> network = [];
        if (policy.Api)
        {
            var payment = await browserApi.SingleMutationAsync(fence, row => BrowserApi.Route(row, "POST", "/payment/check"), "payment check");
            network = [ShopApiRules.Payment(payment, settings.PaymentMethod)];
        }
        await evidence.CheckpointAsync("Demo payment is accepted", rows, network);
    }

    internal async Task OrderAsync(string cartId)
    {
        var fence = await ui.TrafficMarkerAsync();
        await ui.ClickAsync("Confirm the demo order once", ShopControl.Confirm.Selector);
        const string message = "Thanks for your order!";
        const string expected = message + " and one complete invoice number";
        bool Confirmed(ElementState state) => state.Visible && state.Text.Contains(message, StringComparison.Ordinal)
            && OrderExpectation.Invoice(state.Text).Length > 0;
        var observed = ElementState.Absent;
        var exchanges = Array.Empty<NetworkExchange>();
        ElementState confirmation;
        try
        {
            confirmation = await ui.AwaitAsync("Order and invoice are displayed", ShopControl.Confirmation.Selector, expected, async () =>
            {
                observed = await ui.ObserveAsync(ShopControl.Confirmation.Selector);
                if (policy.Api)
                {
                    exchanges = await OrderExchangesAsync(fence);
                    if (exchanges.Length > 1)
                        throw new BusinessComparisonException($"Expected one order mutation, observed {exchanges.Length}.");
                    if (exchanges.Length == 1 && exchanges[0].Status is < 200 or >= 300)
                        throw new BusinessComparisonException($"Original order request returned HTTP {exchanges[0].Status}.");
                }
                return observed;
            }, Confirmed);
        }
        catch (BusinessComparisonException primary) when (policy.Api)
        {
            await RetainIncompleteOrderAsync(fence, cartId, observed, expected, exchanges, primary);
            throw;
        }
        var rows = await evidence.RenderedAsync(ShopControl.Confirmation);
        rows.Add(new Comparison("Order confirmation", expected, confirmation.Text, Confirmed(confirmation)));
        IReadOnlyList<NetworkValidation> network = [];
        if (policy.Api)
        {
            var order = await browserApi.SingleMutationAsync(fence, IsOrderExchange, "order creation");
            network = [ShopApiRules.Order(order, confirmation.Text, product.Expected, cartId)];
        }
        await evidence.CheckpointAsync("Order confirmation and invoice", rows, network);
    }

    private async Task<NetworkExchange[]> OrderExchangesAsync(long fence) =>
        (await ui.TrafficSinceAsync(fence)).Where(IsOrderExchange).ToArray();

    private static bool IsOrderExchange(NetworkExchange row) =>
        row.Method == "POST" && row.Url.AbsolutePath is "/invoices" or "/invoices/guest";

    private async Task RetainIncompleteOrderAsync(long fence, string cartId, ElementState observed, string expected,
        IReadOnlyList<NetworkExchange> exchanges, Exception primary)
    {
        try
        {
            if (exchanges.Count == 0) exchanges = await OrderExchangesAsync(fence);
            var observedText = observed.Visible ? observed.Text : "confirmation region unavailable";
            var count = exchanges.Count.ToString(CultureInfo.InvariantCulture);
            await evidence.CheckpointAsync("Order attempt did not settle",
            [
                new Comparison("Order confirmation", expected, observedText, false),
                new Comparison("Observed order mutations", "1", count, exchanges.Count == 1)
            ], exchanges.Take(2).Select(exchange => ShopApiRules.Order(exchange, observed.Text, product.Expected, cartId)).ToArray());
        }
        catch (Exception secondary) when (secondary != primary) { FailurePreservation.Suppress(primary, secondary); }
    }

    private async Task<Comparison> MoneyAsync(string title, ShopControl control, decimal expected)
    {
        var actual = (await ui.ObserveAsync(control.Selector)).Text;
        return new Comparison(title, "$" + OrderExpectation.Amount(expected), actual, OrderExpectation.Money(actual, expected));
    }

    private async Task<Comparison> ValueAsync(string title, ShopControl control, string expected) =>
        Comparison.Text(title, expected, (await ui.ObserveAsync(control.Selector)).Value);

    private Task FillAsync(ShopControl control, string value) => ui.FillAsync("Enter " + control.Label, control.Selector, value);
}
