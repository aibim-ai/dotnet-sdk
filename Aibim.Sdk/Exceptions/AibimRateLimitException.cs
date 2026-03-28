using System.Net;

namespace Aibim.Sdk.Exceptions;

/// <summary>
/// Thrown when the AIBIM server returns 429 Too Many Requests.
/// </summary>
public sealed class AibimRateLimitException : AibimException
{
    /// <summary>How long to wait before retrying, if the server provided a Retry-After header.</summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>
    /// Creates a new rate limit exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="retryAfter">Suggested wait duration.</param>
    public AibimRateLimitException(string message, TimeSpan? retryAfter = null)
        : base(message, (HttpStatusCode)429)
    {
        RetryAfter = retryAfter;
    }
}
