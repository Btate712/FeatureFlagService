using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace FeatureFlagService.Api.Security;

public sealed class AdminApiKeyEndpointFilter : IEndpointFilter
{
    private const string HeaderName = "X-Admin-Api-Key";

    private readonly IOptions<AdminApiKeyOptions> _options;

    public AdminApiKeyEndpointFilter(IOptions<AdminApiKeyOptions> options)
    {
        _options = options;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out StringValues providedKey) ||
            !IsValidKey(providedKey.ToString()))
        {
            return Results.Unauthorized();
        }

        return await next(context);
    }

    private bool IsValidKey(string providedKey)
    {
        string expectedKey = _options.Value.Value;
        if (string.IsNullOrEmpty(expectedKey) || string.IsNullOrEmpty(providedKey))
        {
            return false;
        }

        byte[] providedBytes = Encoding.UTF8.GetBytes(providedKey);
        byte[] expectedBytes = Encoding.UTF8.GetBytes(expectedKey);

        return CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes);
    }
}
