using FeatureFlagService.Core.Models;

namespace FeatureFlagService.Core.Interfaces;

public interface IFeatureFlagService
{
    Task<IReadOnlyList<FeatureFlag>> GetAllFlagsAsync(CancellationToken cancellationToken = default);
}
