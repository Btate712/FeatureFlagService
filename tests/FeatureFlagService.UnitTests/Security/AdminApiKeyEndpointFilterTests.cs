using FeatureFlagService.Api.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;

namespace FeatureFlagService.UnitTests.Security;

public sealed class AdminApiKeyEndpointFilterTests
{
    [Fact]
    public async Task InvokeAsync_WithMissingHeader_ReturnsUnauthorizedAndDoesNotCallNext()
    {
        AdminApiKeyEndpointFilter filter = CreateFilter("expected-key");
        DefaultHttpContext context = new DefaultHttpContext();
        bool nextCalled = false;

        object? result = await filter.InvokeAsync(
            EndpointFilterInvocationContext.Create(context),
            _ =>
            {
                nextCalled = true;
                return ValueTask.FromResult<object?>(Results.Ok());
            });

        Assert.False(nextCalled);
        Assert.IsType<UnauthorizedHttpResult>(result);
    }

    [Fact]
    public async Task InvokeAsync_WithIncorrectKey_ReturnsUnauthorizedAndDoesNotCallNext()
    {
        AdminApiKeyEndpointFilter filter = CreateFilter("expected-key");
        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers["X-Admin-Api-Key"] = "wrong-key";
        bool nextCalled = false;

        object? result = await filter.InvokeAsync(
            EndpointFilterInvocationContext.Create(context),
            _ =>
            {
                nextCalled = true;
                return ValueTask.FromResult<object?>(Results.Ok());
            });

        Assert.False(nextCalled);
        Assert.IsType<UnauthorizedHttpResult>(result);
    }

    [Fact]
    public async Task InvokeAsync_WithNoKeyConfigured_ReturnsUnauthorizedEvenWithHeaderPresent()
    {
        AdminApiKeyEndpointFilter filter = CreateFilter(string.Empty);
        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers["X-Admin-Api-Key"] = "anything";
        bool nextCalled = false;

        object? result = await filter.InvokeAsync(
            EndpointFilterInvocationContext.Create(context),
            _ =>
            {
                nextCalled = true;
                return ValueTask.FromResult<object?>(Results.Ok());
            });

        Assert.False(nextCalled);
        Assert.IsType<UnauthorizedHttpResult>(result);
    }

    [Fact]
    public async Task InvokeAsync_WithCorrectKey_CallsNext()
    {
        AdminApiKeyEndpointFilter filter = CreateFilter("expected-key");
        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers["X-Admin-Api-Key"] = "expected-key";
        bool nextCalled = false;

        await filter.InvokeAsync(
            EndpointFilterInvocationContext.Create(context),
            _ =>
            {
                nextCalled = true;
                return ValueTask.FromResult<object?>(Results.Ok());
            });

        Assert.True(nextCalled);
    }

    private static AdminApiKeyEndpointFilter CreateFilter(string configuredKey) =>
        new AdminApiKeyEndpointFilter(Options.Create(new AdminApiKeyOptions { Value = configuredKey }));
}
