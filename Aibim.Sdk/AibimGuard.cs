using System.Text.Json;
using Aibim.Sdk.Models;

namespace Aibim.Sdk;

/// <summary>
/// Lightweight client for direct prompt analysis without wrapping an LLM client.
/// Use this to check text for threats before sending to any LLM provider.
/// </summary>
public sealed class AibimGuard : IDisposable
{
    private readonly AibimHttpClient _http;

    /// <summary>
    /// Creates a new AibimGuard instance.
    /// </summary>
    /// <param name="baseUrl">Base URL of the AIBIM server.</param>
    /// <param name="apiKey">Optional API key for authentication.</param>
    public AibimGuard(string baseUrl, string? apiKey = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUrl);
        _http = new AibimHttpClient(baseUrl, apiKey);
    }

    /// <summary>
    /// Analyzes text for prompt injection and other threats.
    /// </summary>
    /// <param name="text">The text to analyze.</param>
    /// <param name="model">Target model identifier. Defaults to "default".</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Analysis results including risk score and decision.</returns>
    public async Task<AnalyzeResponse> AnalyzeAsync(string text, string model = "default", CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var payload = new { text, model };
        var result = await _http.PostAsync("/api/v1/alerts/analyze", payload, ct).ConfigureAwait(false);

        var decision = AibimDecision.Allow;
        if (result.TryGetProperty("decision", out var decProp))
        {
            var decStr = decProp.GetString();
            if (decStr is not null)
            {
                Enum.TryParse(decStr, ignoreCase: true, out decision);
            }
        }

        double riskScore = 0;
        if (result.TryGetProperty("risk_score", out var rsProp))
        {
            riskScore = rsProp.GetDouble();
        }

        bool isSuspicious = false;
        if (result.TryGetProperty("is_suspicious", out var isProp))
        {
            isSuspicious = isProp.GetBoolean();
        }

        var matchedRules = new List<string>();
        if (result.TryGetProperty("matched_rules", out var mrProp) && mrProp.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in mrProp.EnumerateArray())
            {
                var val = item.GetString();
                if (val is not null)
                    matchedRules.Add(val);
            }
        }

        string? correlationId = null;
        if (result.TryGetProperty("correlation_id", out var ciProp))
        {
            correlationId = ciProp.GetString();
        }

        return new AnalyzeResponse
        {
            RiskScore = riskScore,
            IsSuspicious = isSuspicious,
            Decision = decision,
            MatchedRules = matchedRules.AsReadOnly(),
            CorrelationId = correlationId,
        };
    }

    /// <summary>
    /// Checks AIBIM server health.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Health status as a dictionary.</returns>
    public async Task<Dictionary<string, object>> HealthAsync(CancellationToken ct = default)
    {
        var result = await _http.GetRawAsync("/health", ct).ConfigureAwait(false);
        return JsonElementToDict(result);
    }

    /// <summary>
    /// Performs a deep health check of all AIBIM subsystems.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Detailed health status as a dictionary.</returns>
    public async Task<Dictionary<string, object>> DeepHealthAsync(CancellationToken ct = default)
    {
        var result = await _http.GetRawAsync("/health/deep", ct).ConfigureAwait(false);
        return JsonElementToDict(result);
    }

    private static Dictionary<string, object> JsonElementToDict(JsonElement element)
    {
        var dict = new Dictionary<string, object>();

        if (element.ValueKind != JsonValueKind.Object)
            return dict;

        foreach (var prop in element.EnumerateObject())
        {
            dict[prop.Name] = prop.Value.ValueKind switch
            {
                JsonValueKind.String => prop.Value.GetString()!,
                JsonValueKind.Number => prop.Value.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => "null",
                _ => prop.Value.GetRawText(),
            };
        }

        return dict;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _http.Dispose();
    }
}
