using FeatureFlagService.Core.Models;
using FeatureFlagService.Core.Services;
using FeatureFlagService.UnitTests.TestDoubles;

namespace FeatureFlagService.UnitTests.Services;

public sealed class ApplicationServiceTests
{
    [Fact]
    public async Task CreateApplicationAsync_WithValidName_ReturnsSuccessAndPersistsHashedKey()
    {
        FakeApplicationRepository repository = new FakeApplicationRepository();
        FakeApiKeyGenerator generator = new FakeApiKeyGenerator("raw-key");
        FakeApiKeyHasher hasher = new FakeApiKeyHasher();
        ApplicationService service = new ApplicationService(repository, generator, hasher);

        CreateApplicationResult result = await service.CreateApplicationAsync("My App");

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Application);
        Assert.Equal("My App", result.Application!.Name);
        Assert.Equal("raw-key", result.RawApiKey);
        Application persisted = Assert.Single(repository.Applications);
        Assert.Equal(hasher.Hash("raw-key"), persisted.Key.HashedKey);
        Assert.NotEqual("raw-key", persisted.Key.HashedKey);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateApplicationAsync_WithEmptyOrWhitespaceName_ReturnsFailure(string name)
    {
        FakeApplicationRepository repository = new FakeApplicationRepository();
        ApplicationService service = new ApplicationService(
            repository,
            new FakeApiKeyGenerator("raw-key"),
            new FakeApiKeyHasher());

        CreateApplicationResult result = await service.CreateApplicationAsync(name);

        Assert.False(result.IsSuccess);
        Assert.Equal("Name is required.", result.Error);
        Assert.Empty(repository.Applications);
    }

    [Fact]
    public async Task CreateApplicationAsync_WithNameExceedingMaxLength_ReturnsFailure()
    {
        FakeApplicationRepository repository = new FakeApplicationRepository();
        ApplicationService service = new ApplicationService(
            repository,
            new FakeApiKeyGenerator("raw-key"),
            new FakeApiKeyHasher());
        string longName = new string('a', 201);

        CreateApplicationResult result = await service.CreateApplicationAsync(longName);

        Assert.False(result.IsSuccess);
        Assert.Equal("Name must be 200 characters or fewer.", result.Error);
        Assert.Empty(repository.Applications);
    }
}
