using Microsoft.Extensions.DependencyInjection;
using Toolshop.Core;

namespace Toolshop.Tests;

[SetUpFixture]
public class GlobalSetup
{
    public static ServiceProvider Services { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        var services = new ServiceCollection();
        services.AddToolshop();

        Services = services.BuildServiceProvider();
        var session = Services.GetRequiredService<BrowserSession>();
        await session.LaunchBrowserAsync();
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (Services is null) return; 

        var session = Services.GetRequiredService<BrowserSession>();
        await session.CloseAllAsync();

        await Services.DisposeAsync();
    }
}