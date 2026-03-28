using System.Net;

namespace Aibim.Sdk.Exceptions;

/// <summary>
/// Thrown when AIBIM blocks a request due to detected threats.
/// </summary>
public sealed class AibimBlockedException : AibimException
{
    /// <summary>Risk score that triggered the block (0.0–1.0).</summary>
    public double? RiskScore { get; }

    /// <summary>Detection rule IDs that matched.</summary>
    public IReadOnlyList<string> MatchedRules { get; }

    /// <summary>Correlation ID for tracing through AIBIM logs.</summary>
    public string? CorrelationId { get; }

    /// <summary>
    /// Creates a new blocked exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="riskScore">Risk score.</param>
    /// <param name="matchedRules">Matched rule IDs.</param>
    /// <param name="correlationId">Correlation ID.</param>
    public AibimBlockedException(
        string message,
        double? riskScore = null,
        IReadOnlyList<string>? matchedRules = null,
        string? correlationId = null)
        : base(message, HttpStatusCode.Forbidden)
    {
        RiskScore = riskScore;
        MatchedRules = matchedRules ?? [];
        CorrelationId = correlationId;
    }
}
