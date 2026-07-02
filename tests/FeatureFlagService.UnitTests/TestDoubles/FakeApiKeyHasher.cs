using FeatureFlagService.Core.Interfaces;

namespace FeatureFlagService.UnitTests.TestDoubles;

internal sealed class FakeApiKeyHasher : IApiKeyHasher
{
    public string Hash(string rawKey) => $"hashed:{rawKey}";
}
