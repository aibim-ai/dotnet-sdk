using System.Text.Json;

namespace Aibim.Sdk.Rules;

/// <summary>
/// Client for managing AIBIM detection rules.
/// </summary>
public sealed class RulesClient
{
    private readonly AibimHttpClient _http;

    internal RulesClient(AibimHttpClient http) => _http = http;

    /// <summary>
    /// Lists all detection rules for the current tenant.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the list of rules.</returns>
    public async Task<JsonElement> ListAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/rules", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a new detection rule.
    /// </summary>
    /// <param name="rule">Rule definition as an anonymous object or dictionary.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the created rule.</returns>
    public async Task<JsonElement> CreateAsync(object rule, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(rule);

        return await _http.PostAsync("/api/v1/rules", rule, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a detection rule by ID.
    /// </summary>
    /// <param name="ruleId">The rule ID to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the deletion result.</returns>
    public async Task<JsonElement> DeleteAsync(string ruleId, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleId);

        return await _http.DeleteAsync($"/api/v1/rules/{Uri.EscapeDataString(ruleId)}", ct).ConfigureAwait(false);
    }
}
