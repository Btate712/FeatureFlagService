using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Primitives;

namespace FeatureFlagService.Api.Middleware;

public sealed class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "X-Api-Key";

    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IApiKeyHasher apiKeyHasher,
        IApplicationRepository applicationRepository)
    {
        if (context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out StringValues rawKeyHeader) ||
            string.IsNullOrWhiteSpace(rawKeyHeader))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        string hashedKey = apiKeyHasher.Hash(rawKeyHeader.ToString());
        Application? application = await applicationRepository.GetByApiKeyHashAsync(
            hashedKey,
            context.RequestAborted);

        if (application is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        context.Items["Application"] = application;
        await _next(context);
    }
}

public static class ApiKeyMiddlewareExtensions
{
    public static IApplicationBuilder UseApiKeyAuthentication(
        this IApplicationBuilder app) =>
        app.UseMiddleware<ApiKeyMiddleware>();
}
