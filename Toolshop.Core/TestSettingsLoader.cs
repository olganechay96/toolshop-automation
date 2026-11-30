using Microsoft.Extensions.Configuration;

namespace Toolshop.Core;

public static class TestSettingsLoader
{
    public static TestSettings Load()
    {
        var environment = Environment.GetEnvironmentVariable("TEST_ENV");
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false);

        if (!string.IsNullOrEmpty(environment))
        {
            builder.AddJsonFile($"appsettings.{environment}.json", optional: true);
        }

        builder.AddEnvironmentVariables();

        var configuration = builder.Build();

        var settings = configuration.GetSection("TestSettings").Get<TestSettings>();

        return settings
            ?? throw new InvalidOperationException(
                "Section 'TestSettings' not found in appsettings.json");
    }
}
