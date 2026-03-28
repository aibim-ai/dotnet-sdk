using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Aibim.Sdk.Exceptions;

namespace Aibim.Sdk;

/// <summary>
/// Internal HTTP client that handles authentication, retries, and error mapping
/// for all AIBIM API calls.
/// </summary>
internal sealed class AibimHttpClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    private static readonly HashSet<HttpStatusCode> RetryableStatusCodes =
    [
        (HttpStatusCode)429,
        HttpStatusCode.InternalServerError,
        HttpStatusCode.BadGateway,
        HttpStatusCode.ServiceUnavailable,
        HttpStatusCode.GatewayTimeout,
    ];

    private readonly HttpClient _http;
    private readonly int _maxRetries;
    private readonly bool _ownsHttpClient;

    /// <summary>
    /// Creates a new AIBIM HTTP client.
    /// </summary>
    /// <param name="baseUrl">Base URL of the AIBIM server.</param>
    /// <param name="apiKey">API key for authentication.</param>
    /// <param name="timeout">Request timeout.</param>
    /// <param name="maxRetries">Maximum retry attempts on transient failures.</param>
    /// <param name="httpClient">Optional pre-configured HttpClient (for testing/IHttpClientFactory).</param>
    internal AibimHttpClient(
        string baseUrl,
        string? apiKey = null,
        TimeSpan? timeout = null,
        int maxRetries = 3,
        HttpClient? httpClient = null)
    {
        _maxRetries = maxRetries;

        if (httpClient is not null)
        {
            _http = httpClient;
            _ownsHttpClient = false;
        }
        else
        {
            _http = new HttpClient();
            _ownsHttpClient = true;
        }

        _http.BaseAddress = new Uri(baseUrl.TrimEnd('/'));
        _http.Timeout = timeout ?? TimeSpan.FromSeconds(30);

        if (!string.IsNullOrEmpty(apiKey))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }
    }

    /// <summary>
    /// Sends a GET request and returns the unwrapped data element.
    /// </summary>
    internal async Task<JsonElement> GetAsync(string path, CancellationToken ct = default)
    {
        return await SendWithRetryAsync(HttpMethod.Get, path, content: null, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a POST request with a JSON body and returns the unwrapped data element.
    /// </summary>
    internal async Task<JsonElement> PostAsync(string path, object? body = null, CancellationToken ct = default)
    {
        HttpContent? content = null;
        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return await SendWithRetryAsync(HttpMethod.Post, path, content, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a PUT request with a JSON body and returns the unwrapped data element.
    /// </summary>
    internal async Task<JsonElement> PutAsync(string path, object? body = null, CancellationToken ct = default)
    {
        HttpContent? content = null;
        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return await SendWithRetryAsync(HttpMethod.Put, path, content, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a DELETE request and returns the unwrapped data element.
    /// </summary>
    internal async Task<JsonElement> DeleteAsync(string path, CancellationToken ct = default)
    {
        return await SendWithRetryAsync(HttpMethod.Delete, path, content: null, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a raw GET request and returns the full HttpResponseMessage (for health endpoints).
    /// </summary>
    internal async Task<JsonElement> GetRawAsync(string path, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        return doc.RootElement.Clone();
    }

    private async Task<JsonElement> SendWithRetryAsync(
        HttpMethod method,
        string path,
        HttpContent? content,
        CancellationToken ct)
    {
        int attempt = 0;

        while (true)
        {
            using var request = new HttpRequestMessage(method, path);
            if (content is not null)
            {
                // We need to recreate content for retries since it may have been disposed
                if (attempt > 0 && content is StringContent sc)
                {
                    var body = await sc.ReadAsStringAsync(ct).ConfigureAwait(false);
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                }
                else
                {
                    request.Content = content;
                }
            }

            HttpResponseMessage response;
            try
            {
                response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            }
            catch (HttpRequestException ex) when (attempt < _maxRetries)
            {
                await DelayForRetry(attempt, ct).ConfigureAwait(false);
                attempt++;
                continue;
            }

            if (RetryableStatusCodes.Contains(response.StatusCode) && attempt < _maxRetries)
            {
                response.Dispose();
                await DelayForRetry(attempt, ct).ConfigureAwait(false);
                attempt++;
                continue;
            }

            return await HandleResponseAsync(response, ct).ConfigureAwait(false);
        }
    }

    private static async Task DelayForRetry(int attempt, CancellationToken ct)
    {
        var delay = TimeSpan.FromMilliseconds(Math.Min(100 * Math.Pow(2, attempt), 10_000));
        await Task.Delay(delay, ct).ConfigureAwait(false);
    }

    private static async Task<JsonElement> HandleResponseAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = TryExtractError(body) ?? $"AIBIM API error: {response.StatusCode}";

            throw response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => new AibimAuthException(errorMessage),
                HttpStatusCode.Forbidden => BuildBlockedException(body, errorMessage),
                (HttpStatusCode)429 => new AibimRateLimitException(
                    errorMessage,
                    response.Headers.RetryAfter?.Delta),
                _ => new AibimException(errorMessage, response.StatusCode),
            };
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            return default;
        }

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        // Unwrap the { success, data, error } envelope
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data))
        {
            return data.Clone();
        }

        return root.Clone();
    }

    private static string? TryExtractError(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err))
            {
                return err.GetString();
            }
            if (doc.RootElement.TryGetProperty("message", out var msg))
            {
                return msg.GetString();
            }
        }
        catch (JsonException)
        {
            // Body is not JSON
        }

        return null;
    }

    private static AibimBlockedException BuildBlockedException(string body, string message)
    {
        double? riskScore = null;
        List<string>? matchedRules = null;
        string? correlationId = null;

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("risk_score", out var rs))
                riskScore = rs.GetDouble();

            if (root.TryGetProperty("matched_rules", out var mr) && mr.ValueKind == JsonValueKind.Array)
            {
                matchedRules = [];
                foreach (var item in mr.EnumerateArray())
                {
                    var val = item.GetString();
                    if (val is not null)
                        matchedRules.Add(val);
                }
            }

            if (root.TryGetProperty("correlation_id", out var ci))
                correlationId = ci.GetString();
        }
        catch (JsonException)
        {
            // Ignore parse failures
        }

        return new AibimBlockedException(message, riskScore, matchedRules, correlationId);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _http.Dispose();
        }
    }
}
