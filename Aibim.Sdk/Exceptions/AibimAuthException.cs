using System.Net;

namespace Aibim.Sdk.Exceptions;

/// <summary>
/// Thrown when authentication with the AIBIM server fails (401 Unauthorized).
/// </summary>
public sealed class AibimAuthException : AibimException
{
    /// <summary>
    /// Creates a new authentication exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    public AibimAuthException(string message)
        : base(message, HttpStatusCode.Unauthorized)
    {
    }
}
