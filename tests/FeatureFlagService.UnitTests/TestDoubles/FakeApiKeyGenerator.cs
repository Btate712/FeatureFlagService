using FeatureFlagService.Core.Interfaces;

namespace FeatureFlagService.UnitTests.TestDoubles;

internal sealed class FakeApiKeyGenerator : IApiKeyGenerator
{
    private readonly string _key;

    public FakeApiKeyGenerator(string key)
    {
        _key = key;
    }

    public string Generate() => _key;
}
