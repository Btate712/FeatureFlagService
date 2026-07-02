namespace FeatureFlagService.Api.Contracts;

public sealed class ApplicationResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public string ApiKey { get; init; } = string.Empty;
}
