using System.Buffers.Text;
using System.Security.Cryptography;
using FeatureFlagService.Core.Interfaces;

namespace FeatureFlagService.Core.Security;

public sealed class ApiKeyGenerator : IApiKeyGenerator
{
    private const string KeyPrefix = "ffs_";
    private const int KeyByteLength = 32;

    public string Generate()
    {
        byte[] keyBytes = RandomNumberGenerator.GetBytes(KeyByteLength);
        return KeyPrefix + Base64Url.EncodeToString(keyBytes);
    }
}
