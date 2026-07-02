namespace FeatureFlagService.Core.Models;

public sealed class Application
{
    public Guid Id { get; init; }
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public ApplicationKey Key { get; init; } = null!;
}