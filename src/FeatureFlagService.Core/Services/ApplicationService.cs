using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Models;

namespace FeatureFlagService.Core.Services;

public sealed class ApplicationService : IApplicationService
{
    private const int MaxNameLength = 200;

    private readonly IApplicationRepository _applicationRepository;
    private readonly IApiKeyGenerator _apiKeyGenerator;
    private readonly IApiKeyHasher _apiKeyHasher;

    public ApplicationService(
        IApplicationRepository applicationRepository,
        IApiKeyGenerator apiKeyGenerator,
        IApiKeyHasher apiKeyHasher)
    {
        _applicationRepository = applicationRepository;
        _apiKeyGenerator = apiKeyGenerator;
        _apiKeyHasher = apiKeyHasher;
    }

    public async Task<CreateApplicationResult> CreateApplicationAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        string? validationError = ValidateName(name);
        if (validationError is not null)
        {
            return CreateApplicationResult.Failure(validationError);
        }

        string rawApiKey = _apiKeyGenerator.Generate();
        string hashedKey = _apiKeyHasher.Hash(rawApiKey);

        Guid applicationId = Guid.NewGuid();
        Application application = new Application
        {
            Id = applicationId,
            Name = name,
            CreatedAt = DateTimeOffset.UtcNow,
            Key = new ApplicationKey
            {
                Id = Guid.NewGuid(),
                ApplicationId = applicationId,
                HashedKey = hashedKey,
                CreatedAt = DateTimeOffset.UtcNow,
            },
        };

        await _applicationRepository.AddAsync(application, cancellationToken);

        return CreateApplicationResult.Success(application, rawApiKey);
    }

    private static string? ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Name is required.";
        }

        if (name.Length > MaxNameLength)
        {
            return $"Name must be {MaxNameLength} characters or fewer.";
        }

        return null;
    }
}
