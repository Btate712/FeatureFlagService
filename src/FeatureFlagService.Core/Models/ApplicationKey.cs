namespace FeatureFlagService.Core.Models;

public sealed class ApplicationKey
{
    public Guid Id { get; init; }
    public Guid ApplicationId { get; init; }
    public string HashedKey { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
}
