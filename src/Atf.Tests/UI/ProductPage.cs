using Atf.UI;
namespace Atf.Tests.UI;

public sealed class ProductPage(UiActions ui)
{
    public async Task ExpectSelectedNameAsync(string expected)
    {
        await ui.ExpectPathPrefixAsync("Product detail route", "/product/");
        await ui.ExpectTextAsync("Selected product name is preserved", "[data-test='product-name']", expected);
        await ui.ExpectTextAsync("Product detail offers its purchase action", "[data-test='add-to-cart']", "Add to cart");
    }
}
