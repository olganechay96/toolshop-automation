using Microsoft.Extensions.Configuration;

namespace Toolshop.Core;

public class TestSettingsLoader
{
    public static TestSettings Load()
    {
        // 1. прочитать переменную окружения TEST_ENV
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

        // 3. Достаём раздел "TestSettings" и превращаем его в наш record
        var settings = configuration.GetSection("TestSettings").Get<TestSettings>();

        // 4. Если раздела нет — падаем сразу и понятно
        return settings
            ?? throw new InvalidOperationException(
                "Section 'TestSettings' not found in appsettings.json");
    }
}
