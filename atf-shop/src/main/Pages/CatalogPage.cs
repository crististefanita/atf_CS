using Atf.Core;
using Atf.UI;

namespace Atf.Shop.Pages;

public sealed class CatalogPage(UiActions ui)
{
    public Task OpenAsync(Uri baseUrl) => ui.OpenAsync(baseUrl);
    public Task<string> FirstProductNameAsync() => ui.ReadTextAsync("Observe first catalog product", ShopControl.CardNames.Selector);
    public async Task OpenFirstProductAsync()
    {
        var selector = ShopControl.Cards.Selector;
        var card = await ui.AwaitAsync("Selected product card appears", selector, "visible",
            () => ui.ObserveAsync(selector), state => state.Visible);
        var expected = new Uri(await ui.CurrentUrlAsync(), card.Href).AbsolutePath;
        await ui.ClickAsync("Open the selected product", selector);
        var actual = await ui.AwaitAsync("Product page opens", "page URL", "path starts with /product/",
            async () => (await ui.CurrentUrlAsync()).AbsolutePath,
            path => path.StartsWith("/product/", StringComparison.Ordinal));
        await ui.CheckpointAsync("Product detail preserves catalog route", "Practice Shop",
            [Comparison.Text("Selected product route", expected, actual)]);
    }
}
