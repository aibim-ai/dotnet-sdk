namespace Aibim.Sdk.Models;

/// <summary>
/// The security decision made by AIBIM after analyzing a request.
/// </summary>
public enum AibimDecision
{
    /// <summary>Request is safe and allowed to proceed.</summary>
    Allow,

    /// <summary>Request is suspicious but allowed with a warning.</summary>
    Warn,

    /// <summary>Request is blocked due to detected threats.</summary>
    Block
}
