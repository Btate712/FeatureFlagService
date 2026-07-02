using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Security;
using FeatureFlagService.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FeatureFlagService.Core.DependencyInjection;

public static class CoreServiceExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddSingleton<IApiKeyGenerator, ApiKeyGenerator>();
        services.AddSingleton<IApiKeyHasher, ApiKeyHasher>();
        services.AddScoped<IApplicationService, ApplicationService>();

        return services;
    }
}
