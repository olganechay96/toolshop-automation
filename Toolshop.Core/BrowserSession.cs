using Microsoft.Playwright;
namespace Toolshop.Core;

public class BrowserSession : IAsyncDisposable
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private readonly TestSettings _settings;
    
    public BrowserSession(TestSettings settings)
    {
        _settings = settings;
    }

    public async Task LaunchBrowserAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = _settings.Headless });
    }

    public async Task<IBrowserContext> NewContextAsync()
    {
        return await _browser.NewContextAsync(new() { BaseURL = _settings.BaseUrl });
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null) await _browser.CloseAsync();
        _playwright?.Dispose();
    }
}