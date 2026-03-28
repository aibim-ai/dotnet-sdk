using System.Text.Json;

namespace Aibim.Sdk.Tenant;

/// <summary>
/// Client for AIBIM tenant management endpoints.
/// </summary>
public sealed class TenantClient
{
    private readonly AibimHttpClient _http;

    internal TenantClient(AibimHttpClient http) => _http = http;

    /// <summary>
    /// Gets the current tenant's profile.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing tenant information.</returns>
    public async Task<JsonElement> MeAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/tenant/me", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the tenant's configuration.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing tenant configuration.</returns>
    public async Task<JsonElement> GetConfigAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/tenant/config", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Updates the tenant's configuration.
    /// </summary>
    /// <param name="config">Configuration update payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the updated configuration.</returns>
    public async Task<JsonElement> UpdateConfigAsync(object config, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);

        return await _http.PutAsync("/api/v1/tenant/config", config, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the current detection mode.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the detection mode.</returns>
    public async Task<JsonElement> GetDetectionModeAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/tenant/detection-mode", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the detection mode (e.g., "monitor", "enforce", "shadow").
    /// </summary>
    /// <param name="mode">Detection mode configuration.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the updated detection mode.</returns>
    public async Task<JsonElement> SetDetectionModeAsync(object mode, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(mode);

        return await _http.PutAsync("/api/v1/tenant/detection-mode", mode, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists all API keys for the current tenant.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the list of API keys.</returns>
    public async Task<JsonElement> ListApiKeysAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/tenant/keys", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a new API key.
    /// </summary>
    /// <param name="keyConfig">API key configuration (e.g., name, permissions).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the created API key (shown only once).</returns>
    public async Task<JsonElement> CreateApiKeyAsync(object keyConfig, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(keyConfig);

        return await _http.PostAsync("/api/v1/tenant/keys", keyConfig, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an API key by ID.
    /// </summary>
    /// <param name="keyId">The API key ID to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing the deletion result.</returns>
    public async Task<JsonElement> DeleteApiKeyAsync(string keyId, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyId);

        return await _http.DeleteAsync($"/api/v1/tenant/keys/{Uri.EscapeDataString(keyId)}", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the tenant's usage statistics.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing usage data.</returns>
    public async Task<JsonElement> GetUsageAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/tenant/usage", ct).ConfigureAwait(false);
    }
}
