using Toolshop.Core.Pages;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Tests;

public class SearchTests : BaseTest
{
    [TestCase ("Hammer")]
    [TestCase ("Washer")]
    public async Task Search_ByExistingProduct_ReturnsMatchingProducts(string productName)
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        var searchResult = await homePage.SearchAsync(productName);

        Assert.That(searchResult, Is.Not.Empty);
        Assert.That(searchResult, Has.All.Matches<string>(
        n => n.Contains(productName, StringComparison.OrdinalIgnoreCase)));
    }

    [TestCase ("Buba")]
    public async Task Search_ByNonExistingProduct_ShowsNoResults(string productName)
    {

        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        var searchResult = await homePage.SearchAsync(productName);

        Assert.That(searchResult, Is.Empty);

        var noResultMessage = Page.Locator("[data-test='no-results']");
        await Expect(noResultMessage).ToBeVisibleAsync();
    }
}