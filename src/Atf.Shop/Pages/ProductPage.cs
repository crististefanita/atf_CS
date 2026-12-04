using Atf.UI;

namespace Atf.Shop.Pages;

public sealed class ProductPage(UiActions ui)
{
    public async Task ExpectSelectedNameAsync(string expected)
    {
        await ui.ExpectPathPrefixAsync("Product detail route", "/product/");
        await ui.ExpectTextAsync("Selected product name is preserved", ShopControl.ProductName.Selector, expected);
        await ui.ExpectTextAsync("Product detail offers its purchase action", ShopControl.AddToCart.Selector, "Add to cart");
    }
}
