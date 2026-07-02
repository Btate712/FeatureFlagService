namespace FeatureFlagService.Core.Models;

public sealed class CreateApplicationResult
{
    public bool IsSuccess { get; }
    public Application? Application { get; }
    public string? RawApiKey { get; }
    public string? Error { get; }

    private CreateApplicationResult(bool isSuccess, Application? application, string? rawApiKey, string? error)
    {
        IsSuccess = isSuccess;
        Application = application;
        RawApiKey = rawApiKey;
        Error = error;
    }

    public static CreateApplicationResult Success(Application application, string rawApiKey) =>
        new CreateApplicationResult(true, application, rawApiKey, null);

    public static CreateApplicationResult Failure(string error) =>
        new CreateApplicationResult(false, null, null, error);
}
