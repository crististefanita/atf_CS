using Atf.Core;
using Atf.Shop.Configuration;
using Atf.Shop.Pages;
using Atf.Shop.Validation;
using Atf.ShopContracts;
using Atf.UI;
using Atf.UI.Api;
using System.Globalization;

namespace Atf.Shop.Flows;

internal sealed class CatalogStage(UiActions ui, ShopEvidence evidence, ShopSettings settings, bool api)
{
    internal sealed record PreparedProduct(string Id, OrderExpectation Expected, long AdditionFence);

    public async Task<PreparedProduct> PrepareAsync(Uri baseUrl)
    {
        await ui.OpenAsync(baseUrl);
        await HomeAsync();
        await FiltersAsync();
        await GridAsync();
        var searchFence = await ui.TrafficMarkerAsync();
        await ui.FillAsync("Search configured product", ShopControl.Search.Selector, settings.Product);
        await ui.ClickAsync("Submit product search", ShopControl.SearchSubmit.Selector);
        var browserApi = new BrowserApi(ui, api);
        var search = await browserApi.AwaitAsync(searchFence,
            row => row.Method is "GET" or "QUERY" && row.Url.AbsolutePath == "/products/search", "catalog search");
        var selector = SelectedProduct(settings.Product);
        var selected = await ui.AwaitAsync("Configured product appears", selector, "visible",
            () => ui.ObserveAsync(selector), state => state.Visible);
        var path = new Uri(baseUrl, selected.Href).AbsolutePath;
        var id = path[(path.LastIndexOf('/') + 1)..];
        var detailFence = await ui.TrafficMarkerAsync();
        await ui.ClickAsync("Open configured product", selector);
        var product = await ui.AwaitAsync("Product identity settles", ShopControl.ProductName.Selector, settings.Product,
            () => ui.ObserveAsync(ShopControl.ProductName.Selector), state => state.Visible && state.Text == settings.Product);
        var rows = await evidence.RenderedAsync(ShopControl.ProductName, ShopControl.Price, ShopControl.Description,
            ShopControl.Quantity, ShopControl.AddToCart);
        rows.AddRange(await evidence.InteractiveAsync(ShopControl.Quantity, ShopControl.AddToCart));
        rows.Add(Comparison.Text("Configured product name", settings.Product, product.Text));
        var actualPath = (await ui.CurrentUrlAsync()).AbsolutePath;
        var routeMatches = path.StartsWith("/product/", StringComparison.Ordinal) && id.Length > 0 && path == actualPath;
        rows.Add(new Comparison("Selected product route", path, actualPath, routeMatches));
        IReadOnlyList<NetworkValidation> network = [];
        if (api && routeMatches)
        {
            var detail = await browserApi.AwaitAsync(detailFence, row => BrowserApi.Route(row, "GET", "/products/" + id),
                "selected product detail");
            network = [ShopApiRules.Search(search, settings.Product, id), ShopApiRules.Product(detail, settings.Product, id)];
        }
        await evidence.CheckpointAsync("Configured product is ready to buy", rows, network);
        var expected = OrderExpectation.FromUi((await ui.ObserveAsync(ShopControl.Price.Selector)).Text, settings.Quantity);
        await ui.FillAsync("Set configured product quantity", ShopControl.Quantity.Selector, settings.Quantity.ToString(CultureInfo.InvariantCulture));
        var additionFence = await ui.TrafficMarkerAsync();
        await ui.ClickAsync("Add configured product to cart", ShopControl.AddToCart.Selector);
        return new PreparedProduct(id, expected, additionFence);
    }

    private async Task HomeAsync()
    {
        var rows = await evidence.RenderedAsync(ShopControl.Navigation, ShopControl.Brand, ShopControl.Banner);
        rows.Add(Comparison.Text("Navigation display", "flex", (await ui.ObserveAsync(ShopControl.Navigation.Selector)).Display));
        rows.Add(Comparison.Text("Banner visibility", "visible", (await ui.ObserveAsync(ShopControl.Banner.Selector)).Visibility));
        await evidence.CheckpointAsync("Catalog home structure", rows);
    }

    private async Task FiltersAsync()
    {
        var rows = await evidence.RenderedAsync(ShopControl.Sort, ShopControl.PriceRange, ShopControl.Search, ShopControl.SearchReset,
            ShopControl.SearchSubmit, ShopControl.Categories, ShopControl.Brands, ShopControl.Eco);
        var ranges = (await ui.ObserveAsync(ShopControl.PriceRange.Selector)).Count;
        rows.Add(new Comparison("Price range controls", ">= 2", ranges.ToString(CultureInfo.InvariantCulture), ranges >= 2));
        rows.Add(Comparison.Text("Sort display", "block", (await ui.ObserveAsync(ShopControl.Sort.Selector)).Display));
        rows.Add(Comparison.Text("Search visibility", "visible", (await ui.ObserveAsync(ShopControl.Search.Selector)).Visibility));
        await evidence.CheckpointAsync("Catalog filters", rows);
    }

    private async Task GridAsync()
    {
        var rows = await evidence.RenderedAsync(ShopControl.Cards, ShopControl.CardNames, ShopControl.CardImages,
            ShopControl.Pagination, ShopControl.Footer);
        var cards = await ui.ObserveAsync(ShopControl.Cards.Selector);
        var names = await ui.ObserveAsync(ShopControl.CardNames.Selector);
        var images = await ui.ObserveAsync(ShopControl.CardImages.Selector);
        var count = cards.Count.ToString(CultureInfo.InvariantCulture);
        rows.Add(Comparison.Text("Product card names", count, names.Count.ToString(CultureInfo.InvariantCulture)));
        rows.Add(Comparison.Text("Product card images", count, images.Count.ToString(CultureInfo.InvariantCulture)));
        rows.Add(Comparison.Text("Product card display", "flex", cards.Display));
        rows.Add(Comparison.Text("Footer display", "block", (await ui.ObserveAsync(ShopControl.Footer.Selector)).Display));
        await evidence.CheckpointAsync("Catalog product grid", rows);
    }

    private static string SelectedProduct(string name)
    {
        var quoted = "concat('" + name.Replace("'", "',\"'\",'", StringComparison.Ordinal) + "','')";
        return "xpath=//a[starts-with(@data-test,'product-')][.//*[@data-test='product-name' and normalize-space(.)=" + quoted + "]]";
    }
}
