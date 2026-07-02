namespace FeatureFlagService.Api.Endpoints;

public static class HealthEndpoints
{
    public static WebApplication MapHealthCheck(this WebApplication app)
    {
        app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }))
           .WithName("GetHealth")
           .WithTags("Health")
           .AllowAnonymous();

        return app;
    }
}
