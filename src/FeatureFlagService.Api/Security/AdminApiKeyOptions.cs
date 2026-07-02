namespace FeatureFlagService.Api.Security;

public sealed class AdminApiKeyOptions
{
    public const string SectionName = "AdminApiKey";

    public string Value { get; set; } = string.Empty;
}
