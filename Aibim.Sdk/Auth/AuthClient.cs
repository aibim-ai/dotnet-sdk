using System.Text.Json;

namespace Aibim.Sdk.Auth;

/// <summary>
/// Client for AIBIM authentication endpoints.
/// </summary>
public sealed class AuthClient
{
    private readonly AibimHttpClient _http;

    internal AuthClient(AibimHttpClient http) => _http = http;

    /// <summary>
    /// Authenticates with email and password. Returns JWT tokens.
    /// </summary>
    /// <param name="email">User email address.</param>
    /// <param name="password">User password.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing access_token, refresh_token, and user info.</returns>
    public async Task<JsonElement> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        return await _http.PostAsync("/api/v1/auth/login", new { email, password }, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Registers a new user and tenant.
    /// </summary>
    /// <param name="email">User email address.</param>
    /// <param name="password">User password.</param>
    /// <param name="tenantName">Name for the new tenant organization.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing registration result.</returns>
    public async Task<JsonElement> RegisterAsync(string email, string password, string tenantName, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantName);

        return await _http.PostAsync("/api/v1/auth/register", new { email, password, tenant_name = tenantName }, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Refreshes an expired access token using a refresh token.
    /// </summary>
    /// <param name="refreshToken">The refresh token.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing new access_token.</returns>
    public async Task<JsonElement> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

        return await _http.PostAsync("/api/v1/auth/refresh", new { refresh_token = refreshToken }, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Validates the current authentication token.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing validation result.</returns>
    public async Task<JsonElement> ValidateAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/auth/validate", ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the current authenticated user's profile.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>JSON element containing user profile.</returns>
    public async Task<JsonElement> MeAsync(CancellationToken ct = default)
    {
        return await _http.GetAsync("/api/v1/auth/me", ct).ConfigureAwait(false);
    }
}
