using FeatureFlagService.Api.Endpoints;
using FeatureFlagService.Infrastructure.DependencyInjection;
using FeatureFlagService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using IServiceScope scope = app.Services.CreateScope();
    FeatureFlagDbContext dbContext =
        scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapHealthCheck();

app.Run();

public partial class Program { }
