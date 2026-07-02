using FeatureFlagService.Core.Security;

namespace FeatureFlagService.UnitTests.Security;

public sealed class ApiKeyGeneratorTests
{
    [Fact]
    public void Generate_ReturnsNonEmptyKeyWithExpectedPrefix()
    {
        ApiKeyGenerator generator = new ApiKeyGenerator();

        string key = generator.Generate();

        Assert.False(string.IsNullOrWhiteSpace(key));
        Assert.StartsWith("ffs_", key);
    }

    [Fact]
    public void Generate_ReturnsUniqueKeysAcrossCalls()
    {
        ApiKeyGenerator generator = new ApiKeyGenerator();

        string firstKey = generator.Generate();
        string secondKey = generator.Generate();

        Assert.NotEqual(firstKey, secondKey);
    }
}
