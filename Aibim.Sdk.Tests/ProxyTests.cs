using Aibim.Sdk;
using Aibim.Sdk.Exceptions;
using Aibim.Sdk.Models;
using Xunit;

namespace Aibim.Sdk.Tests;

public class ProxyTests
{
    private class MockClientWithBaseAddress
    {
        public Uri BaseAddress { get; set; } = new Uri("https://api.openai.com");
    }

    private class MockClientWithEndpoint
    {
        public Uri Endpoint { get; set; } = new Uri("https://api.openai.com");
    }

    private class MockClientWithBaseUrl
    {
        public string BaseUrl { get; set; } = "https://api.openai.com";
    }

    private class UnsupportedClient
    {
        public int SomeProperty { get; set; } = 42;
    }

    [Fact]
    public void Wrap_SetsBaseAddress()
    {
        var client = new MockClientWithBaseAddress();
        var options = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "test-key" };

        AibimProxy.Wrap(client, options);

        Assert.Equal(new Uri("https://proxy.aibim.ai"), client.BaseAddress);
        Assert.True(AibimProxy.IsWrapped(client));

        AibimProxy.Unwrap(client);
    }

    [Fact]
    public void Wrap_SetsEndpoint()
    {
        var client = new MockClientWithEndpoint();
        var options = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "test-key" };

        AibimProxy.Wrap(client, options);

        Assert.Equal(new Uri("https://proxy.aibim.ai"), client.Endpoint);
        Assert.True(AibimProxy.IsWrapped(client));

        AibimProxy.Unwrap(client);
    }

    [Fact]
    public void Wrap_SetsStringBaseUrl()
    {
        var client = new MockClientWithBaseUrl();
        var options = new AibimOptions { Url = "https://proxy.aibim.ai/", ApiKey = "test-key" };

        AibimProxy.Wrap(client, options);

        Assert.Equal("https://proxy.aibim.ai", client.BaseUrl);
        Assert.True(AibimProxy.IsWrapped(client));

        AibimProxy.Unwrap(client);
    }

    [Fact]
    public void Unwrap_RestoresOriginalUrl()
    {
        var client = new MockClientWithBaseAddress();
        var originalUrl = client.BaseAddress;
        var options = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "test-key" };

        AibimProxy.Wrap(client, options);
        AibimProxy.Unwrap(client);

        Assert.Equal(originalUrl, client.BaseAddress);
        Assert.False(AibimProxy.IsWrapped(client));
    }

    [Fact]
    public void IsWrapped_ReturnsFalseForUnwrappedClient()
    {
        var client = new MockClientWithBaseAddress();
        Assert.False(AibimProxy.IsWrapped(client));
    }

    [Fact]
    public void Wrap_ThrowsOnAlreadyWrapped()
    {
        var client = new MockClientWithBaseAddress();
        var options = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "test-key" };

        AibimProxy.Wrap(client, options);

        var ex = Assert.Throws<AibimException>(() => AibimProxy.Wrap(client, options));
        Assert.Contains("already wrapped", ex.Message);

        AibimProxy.Unwrap(client);
    }

    [Fact]
    public void Unwrap_ThrowsOnNotWrapped()
    {
        var client = new MockClientWithBaseAddress();
        Assert.Throws<AibimException>(() => AibimProxy.Unwrap(client));
    }

    [Fact]
    public void Wrap_ThrowsOnUnsupportedClient()
    {
        var client = new UnsupportedClient();
        var options = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "test-key" };

        Assert.Throws<AibimException>(() => AibimProxy.Wrap(client, options));
    }

    [Fact]
    public void Wrap_ThrowsOnNullClient()
    {
        var options = new AibimOptions { Url = "https://proxy.aibim.ai", ApiKey = "test-key" };
        Assert.Throws<ArgumentNullException>(() => AibimProxy.Wrap(null!, options));
    }

    [Fact]
    public void Wrap_ThrowsOnNullOptions()
    {
        var client = new MockClientWithBaseAddress();
        Assert.Throws<ArgumentNullException>(() => AibimProxy.Wrap(client, null!));
    }

    [Fact]
    public void IsWrapped_ThrowsOnNull()
    {
        Assert.Throws<ArgumentNullException>(() => AibimProxy.IsWrapped(null!));
    }
}
