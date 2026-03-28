namespace Aibim.Sdk.Models;

/// <summary>
/// Response from the AIBIM analyze endpoint.
/// </summary>
public sealed record AnalyzeResponse
{
    /// <summary>Risk score from 0.0 (safe) to 1.0 (malicious).</summary>
    public double RiskScore { get; init; }

    /// <summary>Whether the input is considered suspicious.</summary>
    public bool IsSuspicious { get; init; }

    /// <summary>The security decision.</summary>
    public AibimDecision Decision { get; init; }

    /// <summary>List of detection rule IDs that matched.</summary>
    public IReadOnlyList<string> MatchedRules { get; init; } = [];

    /// <summary>Correlation ID for tracing through AIBIM logs.</summary>
    public string? CorrelationId { get; init; }
}
