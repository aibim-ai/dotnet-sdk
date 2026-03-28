using System.Net.Http.Headers;
using Aibim.Sdk.Models;
using Xunit;

namespace Aibim.Sdk.Tests;

public class ModelsTests
{
    [Fact]
    public void AibimDecision_HasExpectedValues()
    {
        Assert.Equal(0, (int)AibimDecision.Allow);
        Assert.Equal(1, (int)AibimDecision.Warn);
        Assert.Equal(2, (int)AibimDecision.Block);
    }

    [Fact]
    public void AibimDecision_ParsesFromString()
    {
        Assert.True(Enum.TryParse<AibimDecision>("Allow", ignoreCase: true, out var allow));
        Assert.Equal(AibimDecision.Allow, allow);

        Assert.True(Enum.TryParse<AibimDecision>("block", ignoreCase: true, out var block));
        Assert.Equal(AibimDecision.Block, block);

        Assert.True(Enum.TryParse<AibimDecision>("Warn", ignoreCase: true, out var warn));
        Assert.Equal(AibimDecision.Warn, warn);
    }

    [Fact]
    public void AibimResponseMeta_DefaultValues()
    {
        var meta = new AibimResponseMeta();
        Assert.Null(meta.Decision);
        Assert.Null(meta.RiskScore);
        Assert.Null(meta.CacheHit);
        Assert.Null(meta.CorrelationId);
    }

    [Fact]
    public void AibimResponseMeta_WithValues()
    {
        var meta = new AibimResponseMeta
        {
            Decision = AibimDecision.Block,
            RiskScore = 0.95,
            CacheHit = false,
            CorrelationId = "abc-123",
        };
        Assert.Equal(AibimDecision.Block, meta.Decision);
        Assert.Equal(0.95, meta.RiskScore);
        Assert.False(meta.CacheHit);
        Assert.Equal("abc-123", meta.CorrelationId);
    }

    [Fact]
    public void AnalyzeResponse_DefaultValues()
    {
        var resp = new AnalyzeResponse();
        Assert.Equal(0.0, resp.RiskScore);
        Assert.False(resp.IsSuspicious);
        Assert.Equal(AibimDecision.Allow, resp.Decision);
        Assert.Empty(resp.MatchedRules);
        Assert.Null(resp.CorrelationId);
    }

    [Fact]
    public void AnalyzeResponse_WithValues()
    {
        var resp = new AnalyzeResponse
        {
            RiskScore = 0.85,
            IsSuspicious = true,
            Decision = AibimDecision.Block,
            MatchedRules = new List<string> { "INJECT_001", "JAILBREAK_003" }.AsReadOnly(),
            CorrelationId = "corr-1",
        };
        Assert.Equal(0.85, resp.RiskScore);
        Assert.True(resp.IsSuspicious);
        Assert.Equal(AibimDecision.Block, resp.Decision);
        Assert.Equal(2, resp.MatchedRules.Count);
        Assert.Contains("INJECT_001", resp.MatchedRules);
        Assert.Equal("corr-1", resp.CorrelationId);
    }

    [Fact]
    public void AibimOptions_RequiredProperties()
    {
        var opts = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "my-key" };
        Assert.Equal("https://proxy.aibim.ai", opts.Url);
        Assert.Equal("my-key", opts.ApiKey);
    }

    [Fact]
    public void AibimClientConfig_DefaultValues()
    {
        var config = new AibimClientConfig { BaseUrl = "https://aibim.ai", ApiKey = "key" };
        Assert.Equal(TimeSpan.FromSeconds(30), config.Timeout);
        Assert.Equal(3, config.MaxRetries);
    }

    [Fact]
    public void AibimClientConfig_CustomValues()
    {
        var config = new AibimClientConfig
        {
            BaseUrl = "https://custom.aibim.ai",
            ApiKey = "custom-key",
            Timeout = TimeSpan.FromSeconds(60),
            MaxRetries = 5,
        };
        Assert.Equal("https://custom.aibim.ai", config.BaseUrl);
        Assert.Equal("custom-key", config.ApiKey);
        Assert.Equal(TimeSpan.FromSeconds(60), config.Timeout);
        Assert.Equal(5, config.MaxRetries);
    }
}
