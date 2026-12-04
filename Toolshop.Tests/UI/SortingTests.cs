using Toolshop.Core.Pages;

namespace Toolshop.Tests.UI;

public class SortingTests : BaseUITest
{
    [Test]
    public async Task Sorting_ByPriceAscending_OrdersProductsByPrice()
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        var prices = await homePage.SortByAsync("price,asc");

        Assert.That(prices, Is.Ordered.Ascending);
    }

    [Test]
    public async Task Sorting_ByPriceDescending_OrdersProductsByPrice()
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        var prices = await homePage.SortByAsync("price,desc");

        Assert.That(prices, Is.Ordered.Descending);
    }
}