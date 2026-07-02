namespace FeatureFlagService.Core.Interfaces;

public interface IApiKeyHasher
{
    string Hash(string rawKey);
}
