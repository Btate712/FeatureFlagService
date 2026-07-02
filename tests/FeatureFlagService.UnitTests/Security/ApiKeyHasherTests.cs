using FeatureFlagService.Core.Security;

namespace FeatureFlagService.UnitTests.Security;

public sealed class ApiKeyHasherTests
{
    [Fact]
    public void Hash_WithSameInput_ReturnsSameOutput()
    {
        ApiKeyHasher hasher = new ApiKeyHasher();

        string firstHash = hasher.Hash("raw-key");
        string secondHash = hasher.Hash("raw-key");

        Assert.Equal(firstHash, secondHash);
    }

    [Fact]
    public void Hash_WithDifferentInput_ReturnsDifferentOutput()
    {
        ApiKeyHasher hasher = new ApiKeyHasher();

        string firstHash = hasher.Hash("raw-key-one");
        string secondHash = hasher.Hash("raw-key-two");

        Assert.NotEqual(firstHash, secondHash);
    }
}
