using System.Text.Json;
using Aibim.Sdk.Alerts;
using Aibim.Sdk.Auth;
using Aibim.Sdk.Data;
using Aibim.Sdk.Models;
using Aibim.Sdk.Rules;
using Aibim.Sdk.Tenant;

namespace Aibim.Sdk;

/// <summary>
/// Full-featured AIBIM management client providing access to all API endpoints.
/// Sub-clients are lazily initialized on first access.
/// </summary>
public sealed class AibimClient : IDisposable
{
    private readonly AibimHttpClient _http;
    private AuthClient? _auth;
    private RulesClient? _rules;
    private TenantClient? _tenant;
    private DataClient? _data;
    private AlertsClient? _alerts;

    /// <summary>
    /// Creates a new AIBIM management client.
    /// </summary>
    /// <param name="config">Client configuration including base URL and API key.</param>
    public AibimClient(AibimClientConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentException.ThrowIfNullOrWhiteSpace(config.BaseUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(config.ApiKey);

        _http = new AibimHttpClient(
            config.BaseUrl,
            config.ApiKey,
            config.Timeout,
            config.MaxRetries);
    }

    /// <summary>
    /// Authentication operations (login, register, refresh, validate).
    /// </summary>
    public AuthClient Auth => _auth ??= new AuthClient(_http);

    /// <summary>
    /// Detection rule management (list, create, delete).
    /// </summary>
    public RulesClient Rules => _rules ??= new RulesClient(_http);

    /// <summary>
    /// Tenant management (config, detection mode, API keys, usage).
    /// </summary>
    public TenantClient Tenant => _tenant ??= new TenantClient(_http);

    /// <summary>
    /// Data query operations (events, stats, benchmarks, compliance, threat intel).
    /// </summary>
    public DataClient Data => _data ??= new DataClient(_http);

    /// <summary>
    /// Alert management (list, rules, stats).
    /// </summary>
    public AlertsClient Alerts => _alerts ??= new AlertsClient(_http);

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
