using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Models;
using FeatureFlagService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlagService.Infrastructure.Repositories;

public sealed class ApplicationRepository : IApplicationRepository
{
    private readonly FeatureFlagDbContext _dbContext;

    public ApplicationRepository(FeatureFlagDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Application application, CancellationToken cancellationToken = default)
    {
        await _dbContext.Applications.AddAsync(application, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Application?> GetByApiKeyHashAsync(
        string hashedKey,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Applications
            .Include(application => application.Key)
            .AsNoTracking()
            .FirstOrDefaultAsync(application => application.Key.HashedKey == hashedKey, cancellationToken);
    }
}
