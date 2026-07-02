using FeatureFlagService.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlagService.Infrastructure.Persistence;

public sealed class FeatureFlagDbContext : DbContext
{
    public FeatureFlagDbContext(DbContextOptions<FeatureFlagDbContext> options)
        : base(options) { }

    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<ApplicationKey> ApplicationKeys => Set<ApplicationKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FeatureFlagDbContext).Assembly);
    }
}
