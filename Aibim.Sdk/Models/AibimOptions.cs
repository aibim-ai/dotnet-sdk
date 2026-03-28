namespace Aibim.Sdk.Models;

/// <summary>
/// Options for wrapping an LLM client with the AIBIM proxy.
/// </summary>
public sealed class AibimOptions
{
    /// <summary>The AIBIM proxy URL (e.g., "https://your-aibim.example.com").</summary>
    public required string Url { get; init; }

    /// <summary>API key for authenticating with the AIBIM proxy.</summary>
    public required string ApiKey { get; init; }
}
