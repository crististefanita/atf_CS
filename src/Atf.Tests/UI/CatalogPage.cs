using Atf.UI;
namespace Atf.Tests.UI;
/// <summary>Consumer selectors and business navigation remain independent of browser SDKs.</summary>
public sealed class CatalogPage(UiActions ui)
{
    private const string Card = "a[data-test^='product-']";
    public Task OpenAsync(Uri baseUrl) => ui.OpenAsync(baseUrl);
    public Task<string> FirstProductNameAsync() => ui.ReadTextAsync("Observe first catalog product", Card + " [data-test='product-name']");
    public Task OpenFirstProductAsync() => ui.ClickAsync("Open the selected product", Card);
}
