using Toolshop.Core.Pages;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Tests.Ui;

public class SearchTests : BaseUiTest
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

        await Expect(homePage.NoResultsMessage).ToBeVisibleAsync();
    }
}