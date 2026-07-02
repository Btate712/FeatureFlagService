using FeatureFlagService.Api.Contracts;
using FeatureFlagService.Api.Security;
using FeatureFlagService.Core.Interfaces;
using FeatureFlagService.Core.Models;

namespace FeatureFlagService.Api.Endpoints;

public static class ApplicationEndpoints
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        app.MapPost("/applications", CreateApplicationAsync)
           .WithName("CreateApplication")
           .WithTags("Applications")
           .AllowAnonymous()
           .AddEndpointFilter<AdminApiKeyEndpointFilter>();

        return app;
    }

    private static async Task<IResult> CreateApplicationAsync(
        CreateApplicationRequest request,
        IApplicationService applicationService,
        CancellationToken cancellationToken)
    {
        CreateApplicationResult result = await applicationService.CreateApplicationAsync(
            request.Name,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return Results.BadRequest(new { error = result.Error });
        }

        Application application = result.Application!;
        ApplicationResponse response = new ApplicationResponse
        {
            Id = application.Id,
            Name = application.Name,
            CreatedAt = application.CreatedAt,
            ApiKey = result.RawApiKey!,
        };

        return Results.Created($"/applications/{response.Id}", response);
    }
}
