using System.Net.Http.Headers;

namespace Aibim.Sdk.Models;

/// <summary>
/// Metadata parsed from AIBIM response headers (x-aibim-*).
/// </summary>
public sealed record AibimResponseMeta
{
    /// <summary>The security decision (Allow, Warn, Block).</summary>
    public AibimDecision? Decision { get; init; }

    /// <summary>The risk score assigned by the detection pipeline (0.0–1.0).</summary>
    public double? RiskScore { get; init; }

    /// <summary>Whether the response was served from the semantic cache.</summary>
    public bool? CacheHit { get; init; }

    /// <summary>Correlation ID for tracing this request through AIBIM logs.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>
    /// Parses AIBIM-specific headers from an HTTP response.
    /// </summary>
    /// <param name="headers">The response headers to parse.</param>
    /// <returns>A populated <see cref="AibimResponseMeta"/> instance.</returns>
    public static AibimResponseMeta FromHeaders(HttpResponseHeaders headers)
    {
        AibimDecision? decision = null;
        if (headers.TryGetValues("x-aibim-decision", out var decisionValues))
        {
            var raw = decisionValues.FirstOrDefault();
            if (raw is not null && Enum.TryParse<AibimDecision>(raw, ignoreCase: true, out var parsed))
            {
                decision = parsed;
            }
        }

        double? riskScore = null;
        if (headers.TryGetValues("x-aibim-score", out var scoreValues))
        {
            var raw = scoreValues.FirstOrDefault();
            if (raw is not null && double.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture, out var s))
            {
                riskScore = s;
            }
        }

        bool? cacheHit = null;
        if (headers.TryGetValues("x-aibim-cache", out var cacheValues))
        {
            var raw = cacheValues.FirstOrDefault();
            if (raw is not null)
            {
                cacheHit = string.Equals(raw, "hit", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase);
            }
        }

        string? correlationId = null;
        if (headers.TryGetValues("x-correlation-id", out var corrValues))
        {
            correlationId = corrValues.FirstOrDefault();
        }

        return new AibimResponseMeta
        {
            Decision = decision,
            RiskScore = riskScore,
            CacheHit = cacheHit,
            CorrelationId = correlationId,
        };
    }
}
