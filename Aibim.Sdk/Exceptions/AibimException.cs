using System.Net;

namespace Aibim.Sdk.Exceptions;

/// <summary>
/// Base exception for all AIBIM SDK errors.
/// </summary>
public class AibimException : Exception
{
    /// <summary>HTTP status code returned by the server, if applicable.</summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>
    /// Creates a new AIBIM exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="statusCode">HTTP status code, if applicable.</param>
    /// <param name="innerException">Inner exception, if any.</param>
    public AibimException(string message, HttpStatusCode? statusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}
