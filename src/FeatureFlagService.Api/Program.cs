using FeatureFlagService.Api.Endpoints;
using FeatureFlagService.Api.Middleware;
using FeatureFlagService.Api.Security;
using FeatureFlagService.Core.DependencyInjection;
using FeatureFlagService.Infrastructure.DependencyInjection;
using FeatureFlagService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCoreServices();
builder.Services.Configure<AdminApiKeyOptions>(
    builder.Configuration.GetSection(AdminApiKeyOptions.SectionName));

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using IServiceScope scope = app.Services.CreateScope();
    FeatureFlagDbContext dbContext =
        scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseApiKeyAuthentication();

app.MapHealthCheck();
app.MapApplicationEndpoints();

app.Run();

public partial class Program { }
