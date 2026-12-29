using Atf.Core;
using Atf.Shop.Checks.Fixtures;
using Atf.Shop.Pages;

namespace Atf.Shop.Checks;

public sealed class ProductNameTests
{
    [Test]
    public void RefusesDifferentProductIdEvenWhenTheNameMatches()
    {
        const string selectedRoute = "/product/product-a";
        const string redirectedRoute = "/product/product-b";
        var fixture = new ShopFlowFixture
        {
            ClickDestination = new Uri(ShopFlowFixture.UiOrigin, redirectedRoute),
            Observations = new Dictionary<string, ElementState>
            {
                [ShopControl.Cards.Selector] = ElementState.Absent with { Href = selectedRoute, Visible = true },
                [ShopControl.CardNames.Selector] = ElementState.Absent with { Text = "Pliers", Visible = true },
                [ShopControl.ProductName.Selector] = ElementState.Absent with { Text = "Pliers", Visible = true }
            }
        };
        var catalog = new CatalogPage(fixture.Actions());

        var failure = Assert.CatchAsync(async () => await catalog.OpenFirstProductAsync());

        var verdict = fixture.Events.Single(item => item.Title == "Product detail preserves catalog route");
        Assert.That(failure?.Message, Does.Contain("Selected product route"));
        Assert.That(verdict.Failure, Is.SameAs(failure));
        Assert.That(verdict.Comparisons,
            Is.EqualTo(new[] { new Comparison("Selected product route", selectedRoute, redirectedRoute, false) }));
    }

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
