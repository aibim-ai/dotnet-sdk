namespace Aibim.Sdk.Models;

/// <summary>
/// Configuration for the full AIBIM management client.
/// </summary>
public sealed class AibimClientConfig
{
    /// <summary>Base URL of the AIBIM server (e.g., "https://your-aibim.example.com").</summary>
    public required string BaseUrl { get; init; }

    /// <summary>API key or JWT token for authentication.</summary>
    public required string ApiKey { get; init; }

    /// <summary>HTTP request timeout. Defaults to 30 seconds.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>Maximum number of retries on transient failures. Defaults to 3.</summary>
    public int MaxRetries { get; init; } = 3;
}
