using Atf.UI;

namespace Atf.Shop.Pages;

public sealed class CatalogPage(UiActions ui)
{
    public Task OpenAsync(Uri baseUrl) => ui.OpenAsync(baseUrl);
    public Task<string> FirstProductNameAsync() => ui.ReadTextAsync("Observe first catalog product", ShopControl.CardNames.Selector);
    public Task OpenFirstProductAsync() => ui.ClickAsync("Open the selected product", ShopControl.Cards.Selector);
}
