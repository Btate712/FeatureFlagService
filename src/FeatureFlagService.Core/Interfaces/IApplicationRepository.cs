using FeatureFlagService.Core.Models;

namespace FeatureFlagService.Core.Interfaces;

public interface IApplicationRepository
{
    Task AddAsync(Application application, CancellationToken cancellationToken = default);

    Task<Application?> GetByApiKeyHashAsync(string hashedKey, CancellationToken cancellationToken = default);
}
