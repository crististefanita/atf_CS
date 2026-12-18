using Atf.Core;
using Atf.UI;
using System.Text.RegularExpressions;

namespace Atf.Shop.Pages;

public sealed class ProductPage(UiActions ui)
{
    public async Task<string> ObserveNameAsync()
    {
        var selector = ShopControl.ProductName.Selector;
        var heading = await ui.ObserveAsync(selector);
        if (!heading.Visible) return "";
        if (!heading.Text.EndsWith("ECO", StringComparison.Ordinal)) return heading.Text;
        var badge = await ui.ObserveAsync(selector + " > [data-test='eco-badge']");
        return badge.Visible && badge.Text == "ECO" ? Regex.Replace(heading.Text, @"\s+ECO\z", "") : heading.Text;
    }

    public async Task ExpectSelectedNameAsync(string expected)
    {
        var name = await ui.AwaitAsync("Product detail name appears", ShopControl.ProductName.Selector, "visible name",
            ObserveNameAsync, value => !string.IsNullOrWhiteSpace(value));
        await ui.CheckpointAsync("Selected product name is preserved", ShopControl.ProductName.Selector,
            [Comparison.Text("Selected product name is preserved", expected, name)]);
        await ui.ExpectTextAsync("Product detail offers its purchase action", ShopControl.AddToCart.Selector, "Add to cart");
    }
}
