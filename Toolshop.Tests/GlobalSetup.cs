using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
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

        var settings = Services.GetRequiredService<TestSettings>();
        Assertions.SetDefaultExpectTimeout(settings.ExpectTimeoutMs);
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (Services is not null) await Services.DisposeAsync();
    }
}