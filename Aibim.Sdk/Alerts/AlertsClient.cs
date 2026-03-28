using System.Text.Json;

namespace Aibim.Sdk.Alerts;

/// <summary>
/// Client for AIBIM alert management endpoints.
/// </summary>
public sealed class AlertsClient
{
    private readonly AibimHttpClient _http;

    internal AlertsClient(AibimHttpClient http) => _http = http;

    /// <summary>
    /// Lists security alerts.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the list of alerts.</returns>
    public async Task<JsonElement> ListAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/alerts", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists alert rules.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the list of alert rules.</returns>
    public async Task<JsonElement> ListRulesAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/alerts/rules", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a new alert rule.
    /// </summary>
    /// <param name="rule">Alert rule definition.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the created alert rule.</returns>
    public async Task<JsonElement> CreateRuleAsync(object rule, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(rule);

        return await _http.PostAsync("/api/v1/alerts/rules", rule, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets alert statistics.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing alert statistics.</returns>
    public async Task<JsonElement> StatsAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/alerts/stats", ct).ConfigureAwait(false);
    }
}
