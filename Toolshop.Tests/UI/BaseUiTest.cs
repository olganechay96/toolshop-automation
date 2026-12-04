using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Toolshop.Core;

namespace Toolshop.Tests.Ui;

public abstract class BaseUiTest
{
    private IBrowserContext _context = null!;
    protected IPage Page { get; private set; } = null!;

    [SetUp]
    public async Task SetUp()
    {
        var session = GlobalSetup.Services.GetRequiredService<BrowserSession>();

        _context = await session.NewContextAsync();
        Page = await _context.NewPageAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        if (_context is not null) await _context.CloseAsync();
    }
}