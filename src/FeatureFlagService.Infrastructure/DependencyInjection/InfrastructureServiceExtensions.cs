using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Infrastructure.Persistence;
using FeatureFlagService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FeatureFlagService.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<FeatureFlagDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IFeatureFlagRepository, FeatureFlagRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();

        return services;
    }
}
