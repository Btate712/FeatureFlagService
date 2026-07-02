namespace FeatureFlagService.Core.Models;

public sealed class FeatureFlag
{
    public Guid Id { get; init; }
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
}
