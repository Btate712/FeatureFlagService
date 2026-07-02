using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Models;
using FeatureFlagService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlagService.Infrastructure.Repositories;

public sealed class FeatureFlagRepository : IFeatureFlagRepository
{
    private readonly FeatureFlagDbContext _dbContext;

    public FeatureFlagRepository(FeatureFlagDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<FeatureFlag>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.FeatureFlags
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
