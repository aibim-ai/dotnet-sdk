using System.Net;
using Aibim.Sdk.Exceptions;
using Xunit;

namespace Aibim.Sdk.Tests;

public class ErrorsTests
{
    [Fact]
    public void AibimException_HasMessageAndStatusCode()
    {
        var ex = new AibimException("something went wrong", HttpStatusCode.InternalServerError);
        Assert.Equal("something went wrong", ex.Message);
        Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
    }

    [Fact]
    public void AibimException_NullStatusCode()
    {
        var ex = new AibimException("error without status");
        Assert.Equal("error without status", ex.Message);
        Assert.Null(ex.StatusCode);
    }

    [Fact]
    public void AibimException_WithInnerException()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new AibimException("outer", null, inner);
        Assert.Equal("outer", ex.Message);
        Assert.Same(inner, ex.InnerException);
    }

    [Fact]
    public void AibimBlockedException_HasRiskScoreAndRules()
    {
        var rules = new List<string> { "INJECT_001", "JAILBREAK_003" };
        var ex = new AibimBlockedException("blocked", 0.95, rules, "corr-123");

        Assert.Equal("blocked", ex.Message);
        Assert.Equal(0.95, ex.RiskScore);
        Assert.Equal(2, ex.MatchedRules.Count);
        Assert.Contains("INJECT_001", ex.MatchedRules);
        Assert.Equal("corr-123", ex.CorrelationId);
        Assert.Equal(HttpStatusCode.Forbidden, ex.StatusCode);
    }

    [Fact]
    public void AibimBlockedException_NullRules()
    {
        var ex = new AibimBlockedException("blocked", 0.8);
        Assert.Empty(ex.MatchedRules);
        Assert.Null(ex.CorrelationId);
    }

    [Fact]
    public void AibimAuthException_Has401Status()
    {
        var ex = new AibimAuthException("invalid API key");
        Assert.Equal("invalid API key", ex.Message);
        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }

    [Fact]
    public void AibimRateLimitException_Has429StatusAndRetryAfter()
    {
        var ex = new AibimRateLimitException("too many requests", TimeSpan.FromSeconds(30));
        Assert.Equal("too many requests", ex.Message);
        Assert.Equal((HttpStatusCode)429, ex.StatusCode);
        Assert.Equal(TimeSpan.FromSeconds(30), ex.RetryAfter);
    }

    [Fact]
    public void AibimRateLimitException_NullRetryAfter()
    {
        var ex = new AibimRateLimitException("rate limited");
        Assert.Null(ex.RetryAfter);
    }

    [Fact]
    public void AllExceptions_InheritFromAibimException()
    {
        Assert.IsAssignableFrom<AibimException>(new AibimBlockedException("b"));
        Assert.IsAssignableFrom<AibimException>(new AibimAuthException("a"));
        Assert.IsAssignableFrom<AibimException>(new AibimRateLimitException("r"));
    }

    [Fact]
    public void AllExceptions_InheritFromSystemException()
    {
        Assert.IsAssignableFrom<Exception>(new AibimException("e"));
        Assert.IsAssignableFrom<Exception>(new AibimBlockedException("b"));
        Assert.IsAssignableFrom<Exception>(new AibimAuthException("a"));
        Assert.IsAssignableFrom<Exception>(new AibimRateLimitException("r"));
    }
}
