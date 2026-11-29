using System.Globalization;
using NUnit.Framework.Constraints;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Tests;

public class SortingTests : BaseTest
{
    [Test]
    public async Task Sorting_ByPriceAscending_OrdersProductsByPrice()
    {
        var prices = await SortAndGetPricesAsync("price,asc");

        Assert.That(prices, Is.Ordered.Ascending);
    }

    [Test]
    public async Task Sorting_ByPriceDescending_OrdersProductsByPrice()
    {
        var prices = await SortAndGetPricesAsync("price,desc");

        Assert.That(prices, Is.Ordered.Descending);
    }

    private async Task<IReadOnlyCollection<decimal>> SortAndGetPricesAsync(string sortingType)
    {
        await Page.GotoAsync("/");

        var response = await Page.RunAndWaitForResponseAsync(
        async () => await Page.Locator("[data-test='sort']").SelectOptionAsync(sortingType),
        r => r.Url.EndsWith("/products")
        && r.Request.PostData != null
        && r.Request.PostData.Contains(sortingType)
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

        return prices;
    }
}