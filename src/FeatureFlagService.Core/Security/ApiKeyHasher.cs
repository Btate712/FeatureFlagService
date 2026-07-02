using System.Security.Cryptography;
using System.Text;
using FeatureFlagService.Core.Interfaces;

namespace FeatureFlagService.Core.Security;

public sealed class ApiKeyHasher : IApiKeyHasher
{
    public string Hash(string rawKey)
    {
        byte[] rawKeyBytes = Encoding.UTF8.GetBytes(rawKey);
        byte[] hashBytes = SHA256.HashData(rawKeyBytes);
        return Convert.ToHexStringLower(hashBytes);
    }
}
