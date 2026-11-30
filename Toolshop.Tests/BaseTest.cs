using Microsoft.Playwright;
using Toolshop.Core;

namespace Toolshop.Tests;

public abstract class BaseTest
{
    private BrowserSession _session = null!;
    protected IPage Page { get; private set; } = null!;
    
    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        var settings = TestSettingsLoader.Load();
        _session = new BrowserSession(settings);
        await _session.LaunchBrowserAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        Page = await _session.OpenNewPageAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _session.CloseContextAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        await _session.CloseAllAsync();
    }
}