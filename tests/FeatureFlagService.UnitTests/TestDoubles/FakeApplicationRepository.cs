using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Models;

namespace FeatureFlagService.UnitTests.TestDoubles;

internal sealed class FakeApplicationRepository : IApplicationRepository
{
    public List<Application> Applications { get; } = new List<Application>();

    public Task AddAsync(Application application, CancellationToken cancellationToken = default)
    {
        Applications.Add(application);
        return Task.CompletedTask;
    }

    public Task<Application?> GetByApiKeyHashAsync(
        string hashedKey,
        CancellationToken cancellationToken = default)
    {
        Application? application = Applications.FirstOrDefault(a => a.Key.HashedKey == hashedKey);
        return Task.FromResult(application);
    }
}
