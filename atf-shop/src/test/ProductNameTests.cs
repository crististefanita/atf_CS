using Atf.Core;
using Atf.Shop.Checks.Fixtures;
using Atf.Shop.Pages;

namespace Atf.Shop.Checks;

public sealed class ProductNameTests
{
    [TestCase("Wood Saw\nECO", true, "ECO", "Wood Saw")]
    [TestCase("Other Saw ECO", true, "ECO", "Other Saw")]
    [TestCase("Wood Saw ECO", false, "ECO", "Wood Saw ECO")]
    [TestCase("Wood Saw ECO", true, "SALE", "Wood Saw ECO")]
    [TestCase("Wood Saw ECOPRO", true, "ECO", "Wood Saw ECOPRO")]
    public async Task ProjectsOnlyAnObservedEcoBadge(string heading, bool visible, string badge, string expected)
    {
        var selector = ShopControl.ProductName.Selector;
        var fixture = new ShopFlowFixture
        {
            Observations = new Dictionary<string, ElementState>
            {
                [selector] = ElementState.Absent with { Text = heading, Visible = true },
                [selector + " > [data-test='eco-badge']"] = ElementState.Absent with { Text = badge, Visible = visible },
            },
        };
        Assert.That(await new ProductPage(fixture.Actions()).ObserveNameAsync(), Is.EqualTo(expected));
    }
}
