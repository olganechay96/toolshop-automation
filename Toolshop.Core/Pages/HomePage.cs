using System.Globalization;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Core.Pages;

public class HomePage
{
    private readonly IPage _page;

    public HomePage(IPage page)
    {
        _page = page;
    }

    private ILocator SearchInput => _page.Locator("[data-test='search-query']");
    private ILocator SearchButton => _page.Locator("[data-test='search-submit']");
    private ILocator SortSelect => _page.Locator("[data-test='sort']");
    private ILocator ProductNames => _page.Locator("[data-test='product-name']");
    private ILocator ProductPrices => _page.Locator("[data-test='product-price']");
    public ILocator NoResultsMessage => _page.Locator("[data-test='no-results']");
    public ILocator HomeLink => _page.GetByRole(AriaRole.Link, new() { Name = "Home" });
    public ILocator SignInLink => _page.GetByRole(AriaRole.Link, new() { Name = "Sign in" });


    public async Task OpenAsync()
    {
        await _page.RunAndWaitForResponseAsync(
        async () => await _page.GotoAsync("/"),
        r => r.Url.EndsWith("/products") && r.Status == 200);
        
        await Expect(ProductNames.First).ToBeVisibleAsync();
    }

    public async Task<IReadOnlyList<string>> SearchAsync(string query)
    {
        await SearchInput.FillAsync(query);

        var response = await _page.RunAndWaitForResponseAsync(
            async () => await SearchButton.ClickAsync(),
            r => r.Url.Contains("/products/search") && r.Status == 200);

        var json = await response.JsonAsync();
        var products = json!.Value.GetProperty("data");
        var expectedCount = products.GetArrayLength();

        await Expect(ProductNames).ToHaveCountAsync(expectedCount);
        var names = await ProductNames.AllTextContentsAsync();

        return names;
    }

    public async Task<IReadOnlyList<decimal>> SortByAsync(string sortingType)
    {
        var response = await _page.RunAndWaitForResponseAsync(
            async () => await SortSelect.SelectOptionAsync(sortingType),
            r => r.Url.EndsWith("/products")
            && r.Request.PostData != null
            && r.Request.PostData.Contains(sortingType)
            && r.Status == 200);

        var json = await response.JsonAsync();
        var apiNames = json!.Value.GetProperty("data")
        .EnumerateArray()
        .Select(p => p.GetProperty("name").GetString()!)
        .ToArray();

        await Expect(ProductNames).ToHaveTextAsync(apiNames);
        await Expect(ProductPrices).ToHaveCountAsync(apiNames.Length);

        var priceTexts = await ProductPrices.AllTextContentsAsync();
        var prices = priceTexts.Select(x => decimal.Parse(x.Trim().Replace("$", ""), CultureInfo.InvariantCulture)).ToList();


        return prices;
    }
}