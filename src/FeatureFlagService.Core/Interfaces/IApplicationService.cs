using FeatureFlagService.Core.Models;

namespace FeatureFlagService.Core.Interfaces;

public interface IApplicationService
{
    Task<CreateApplicationResult> CreateApplicationAsync(string name, CancellationToken cancellationToken = default);
}
