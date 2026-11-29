using System.Globalization;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Tests;

public class SortingTests : BaseTest
{
    [Test]
    public async Task Sorting_ByPrice_ReturnsMatchingProducts()
    {
        await Page.GotoAsync("/");

        var response = await Page.RunAndWaitForResponseAsync(
        async () => await Page.Locator("[data-test='sort']").SelectOptionAsync("price,desc"),
        r => r.Url.EndsWith("/products")
        && r.Request.PostData != null
        && r.Request.PostData.Contains("price,desc")
        && r.Status == 200);
        
        var json = await response.JsonAsync();
        var apiNames = json!.Value.GetProperty("data")
        .EnumerateArray()
        .Select(p => p.GetProperty("name").GetString()!)
        .ToArray();
        
        var productNames = Page.Locator("[data-test='product-name']");
        await Expect(productNames).ToHaveTextAsync(apiNames);

        var priceTexts = await Page.Locator("[data-test='product-price']").AllTextContentsAsync();
        var prices = priceTexts.Select(x => decimal.Parse(x.Trim().Replace("$", ""), CultureInfo.InvariantCulture)).ToList();

        Assert.That(prices, Has.Count.EqualTo(apiNames.Length)); 
        Assert.That(prices, Is.Ordered.Descending);
    }
}