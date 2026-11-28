using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Tests;

public class SearchTests : BaseTest
{
    [TestCase ("Hammer")]
    [TestCase ("Washer")]
    public async Task Search_ByExistingProduct_ReturnsMatchingProducts(string productName)
    {
        var searchResult = await SearchAsync(productName);

        Assert.That(searchResult, Is.Not.Empty);
        Assert.That(searchResult, Has.All.Matches<string>(
        n => n.Contains(productName, StringComparison.OrdinalIgnoreCase)));
    }

    [TestCase ("Buba")]
    public async Task Search_ByNonExistingProduct_ShowsNoResults(string productName)
    {

        var searchResult = await SearchAsync(productName);

        Assert.That(searchResult, Is.Empty);

        var noResultMessage = Page.Locator("[data-test='no-results']");
        await Expect(noResultMessage).ToBeVisibleAsync();
    }

    private async Task<IReadOnlyCollection<string>> SearchAsync(string query)
    {
        await Page.GotoAsync("/");

        await Page.Locator("[data-test='search-query']").FillAsync(query);
        
        var searchButton = Page.Locator("[data-test='search-submit']");
        var response = await Page.RunAndWaitForResponseAsync(
            async () => await searchButton.ClickAsync(),
            r => r.Url.Contains("/products/search") && r.Status == 200);

        var json = await response.JsonAsync();
        var products = json!.Value.GetProperty("data");
        var expectedCount = products.GetArrayLength();

        var productNames = Page.Locator("[data-test='product-name']");
        await Expect(productNames).ToHaveCountAsync(expectedCount);
        var names = await productNames.AllTextContentsAsync();

        return names;
    }
}