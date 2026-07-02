using FeatureFlagService.Api.Security;
using FeatureFlagService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FeatureFlagService.IntegrationTests.Fixtures;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AdminApiKey = "test-admin-key";

    private readonly PostgreSqlFixture _postgresFixture = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<FeatureFlagDbContext>>();
            services.RemoveAll<FeatureFlagDbContext>();

            services.AddDbContext<FeatureFlagDbContext>(options =>
                options.UseNpgsql(_postgresFixture.ConnectionString));

            services.Configure<AdminApiKeyOptions>(options => options.Value = AdminApiKey);
        });
    }

    public async Task InitializeAsync()
    {
        await _postgresFixture.InitializeAsync();

        using IServiceScope scope = Services.CreateScope();
        FeatureFlagDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgresFixture.DisposeAsync();
        await base.DisposeAsync();
    }
}
