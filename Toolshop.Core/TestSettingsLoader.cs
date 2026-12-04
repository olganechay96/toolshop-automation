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
        
        var settings = configuration.GetSection("TestSettings").Get<TestSettings>()
        ?? throw new InvalidOperationException("Section 'TestSettings' not found in appsettings.json");
        
        if (!Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException(
                $"TestSettings.BaseUrl is not a valid absolute URL: '{settings.BaseUrl}'");
        }

        if (!Uri.TryCreate(settings.ApiBaseUrl, UriKind.Absolute, out _))
        {
            throw new InvalidOperationException(
                $"TestSettings.ApiBaseUrl is not a valid absolute URL: '{settings.ApiBaseUrl}'");
        }

        if (settings.ActionTimeoutMs <= 0)   
        {
            throw new InvalidOperationException(
                $"TestSettings.ActionTimeoutMs must be greater than 0, but was {settings.ActionTimeoutMs}");
        }
        
        if (settings.ExpectTimeoutMs <= 0)
        {
            throw new InvalidOperationException(
                $"TestSettings.ExpectTimeoutMs must be greater than 0, but was {settings.ExpectTimeoutMs}");
        }

        return settings;
    }
}
