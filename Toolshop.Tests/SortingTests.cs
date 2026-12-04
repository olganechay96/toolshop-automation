using Toolshop.Core.Pages;

namespace Toolshop.Tests;

public class SortingTests : BaseTest
{
    [Test]
    [Repeat(5)]
    public async Task Sorting_ByPriceAscending_OrdersProductsByPrice()
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        var prices = await homePage.SortByAsync("price,asc");

        Assert.That(prices, Is.Ordered.Ascending);
    }

    [Test]
    [Repeat(5)]
    public async Task Sorting_ByPriceDescending_OrdersProductsByPrice()
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        var prices = await homePage.SortByAsync("price,desc");

        Assert.That(prices, Is.Ordered.Descending);
    }
}