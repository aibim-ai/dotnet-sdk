using System.Text.Json;

namespace Aibim.Sdk.Data;

/// <summary>
/// Client for AIBIM data query endpoints (events, stats, benchmarks, compliance, etc.).
/// </summary>
public sealed class DataClient
{
    private readonly AibimHttpClient _http;

    internal DataClient(AibimHttpClient http) => _http = http;

    /// <summary>
    /// Gets detection events with optional query parameters.
    /// </summary>
    /// <param name="limit">Maximum number of events to return.</param>
    /// <param name="offset">Number of events to skip.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing detection events.</returns>
    public async Task<JsonElement> EventsAsync(int? limit = null, int? offset = null, CancellationToken ct = default)
    {
        var query = BuildQuery(("limit", limit?.ToString()), ("offset", offset?.ToString()));
        return await _http.GetAsync($"/api/v1/data/events{query}", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets real-time statistics.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing real-time stats.</returns>
    public async Task<JsonElement> RealtimeStatsAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/data/stats/realtime", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets benchmark results for monitored models.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing benchmark data.</returns>
    public async Task<JsonElement> BenchmarksAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/data/benchmarks/models", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets compliance framework statuses.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing compliance data.</returns>
    public async Task<JsonElement> ComplianceAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/data/compliance/frameworks", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets trust scores for AI agents.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing agent trust data.</returns>
    public async Task<JsonElement> TrustAgentsAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/data/trust/agents", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the threat intelligence feed.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing threat intel data.</returns>
    public async Task<JsonElement> ThreatFeedAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/data/threat-intel/feed", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets Data Loss Prevention (DLP) events.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing DLP event data.</returns>
    public async Task<JsonElement> DlpEventsAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/data/dlp/events", ct).ConfigureAwait(false);
    }

    private static string BuildQuery(params (string key, string? value)[] parameters)
    {
        var pairs = parameters
            .Where(p => p.value is not null)
            .Select(p => $"{Uri.EscapeDataString(p.key)}={Uri.EscapeDataString(p.value!)}");

        var query = string.Join("&", pairs);
        return string.IsNullOrEmpty(query) ? "" : $"?{query}";
    }
}
