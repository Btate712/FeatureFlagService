using System.Net;
using System.Net.Http.Json;
using FeatureFlagService.Api.Contracts;
using FeatureFlagService.Core.Models;
using FeatureFlagService.Infrastructure.Persistence;
using FeatureFlagService.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FeatureFlagService.IntegrationTests;

public sealed class ApplicationEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ApplicationEndpointTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateApplication_WithValidName_Returns201AndPersistsHashedKey()
    {
        CreateApplicationRequest request = new CreateApplicationRequest { Name = "Integration Test App" };

        HttpResponseMessage response = await _client.PostAsJsonAsync("/applications", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        ApplicationResponse? body = await response.Content.ReadFromJsonAsync<ApplicationResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.ApiKey));

        using IServiceScope scope = _factory.Services.CreateScope();
        FeatureFlagDbContext dbContext = scope.ServiceProvider.GetRequiredService<FeatureFlagDbContext>();

        Application? persisted = await dbContext.Applications
            .Include(application => application.Key)
            .FirstOrDefaultAsync(application => application.Id == body.Id);

        Assert.NotNull(persisted);
        Assert.NotEqual(body.ApiKey, persisted!.Key.HashedKey);
    }

    [Fact]
    public async Task CreateApplication_WithEmptyName_Returns400()
    {
        CreateApplicationRequest request = new CreateApplicationRequest { Name = string.Empty };

        HttpResponseMessage response = await _client.PostAsJsonAsync("/applications", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
