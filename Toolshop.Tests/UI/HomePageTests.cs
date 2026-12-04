using Microsoft.Playwright;
using Toolshop.Core.Pages;
using static Microsoft.Playwright.Assertions;

namespace Toolshop.Tests.UI;

public class HomePageTests : BaseUITest
{
    [Test]
    public async Task HomePage_Opens()
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        await Expect(homePage.HomeLink).ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_SignIn_Link_Is_Available()
    {
        var homePage = new HomePage(Page);
        await homePage.OpenAsync();

        await Expect(homePage.SignInLink).ToBeVisibleAsync();
        await Expect(homePage.SignInLink).ToHaveTextAsync("Sign in");
    }
}