using FeatureFlagService.Api.Middleware;
using FeatureFlagService.Core.Models;
using FeatureFlagService.UnitTests.TestDoubles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace FeatureFlagService.UnitTests.Middleware;

public sealed class ApiKeyMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WithAllowAnonymousEndpoint_SkipsAuthenticationAndCallsNext()
    {
        bool nextCalled = false;
        ApiKeyMiddleware middleware = new ApiKeyMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        DefaultHttpContext context = new DefaultHttpContext();
        context.SetEndpoint(new Endpoint(
            requestDelegate: null,
            metadata: new EndpointMetadataCollection(new AllowAnonymousAttribute()),
            displayName: "anonymous"));

        await middleware.InvokeAsync(context, new FakeApiKeyHasher(), new FakeApplicationRepository());

        Assert.True(nextCalled);
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_WithMissingHeader_Returns401AndDoesNotCallNext()
    {
        bool nextCalled = false;
        ApiKeyMiddleware middleware = new ApiKeyMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        DefaultHttpContext context = new DefaultHttpContext();

        await middleware.InvokeAsync(context, new FakeApiKeyHasher(), new FakeApplicationRepository());

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_WithUnknownKey_Returns401AndDoesNotCallNext()
    {
        bool nextCalled = false;
        ApiKeyMiddleware middleware = new ApiKeyMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers["X-Api-Key"] = "unknown-key";

        await middleware.InvokeAsync(context, new FakeApiKeyHasher(), new FakeApplicationRepository());

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_WithValidKey_CallsNextAndPopulatesContextItems()
    {
        FakeApiKeyHasher hasher = new FakeApiKeyHasher();
        Application application = new Application
        {
            Id = Guid.NewGuid(),
            Name = "Test App",
            CreatedAt = DateTimeOffset.UtcNow,
            Key = new ApplicationKey
            {
                Id = Guid.NewGuid(),
                ApplicationId = Guid.NewGuid(),
                HashedKey = hasher.Hash("valid-key"),
                CreatedAt = DateTimeOffset.UtcNow,
            },
        };
        FakeApplicationRepository repository = new FakeApplicationRepository();
        repository.Applications.Add(application);

        bool nextCalled = false;
        ApiKeyMiddleware middleware = new ApiKeyMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers["X-Api-Key"] = "valid-key";

        await middleware.InvokeAsync(context, hasher, repository);

        Assert.True(nextCalled);
        Assert.Same(application, context.Items["Application"]);
    }
}
