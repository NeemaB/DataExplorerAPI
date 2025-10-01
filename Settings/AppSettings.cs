public class AppSettings
{
    public string ApiKey { get; set; } = String.Empty;
    public string OpenRouterModel { get; set; } = String.Empty;

    public string OpenRouterEndpoint { get; set; } = "https://openrouter.ai/api/v1";

    public int MaxTSQLRetryAttempts { get; set; } = 3;
}