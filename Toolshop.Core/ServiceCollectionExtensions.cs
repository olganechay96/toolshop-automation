using Microsoft.Extensions.DependencyInjection;

namespace Toolshop.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddToolshop(this IServiceCollection services)
    {
        services.AddSingleton(TestSettingsLoader.Load());
        services.AddSingleton<BrowserSession>();
        return services;
    }
}