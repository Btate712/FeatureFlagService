using FeatureFlagService.Core.Models;

namespace FeatureFlagService.Core.Interfaces;

public interface IFeatureFlagRepository
{
    Task<IReadOnlyList<FeatureFlag>> GetAllAsync(CancellationToken cancellationToken = default);
}
