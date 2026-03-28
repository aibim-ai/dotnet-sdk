using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using Aibim.Sdk.Exceptions;
using Aibim.Sdk.Models;

namespace Aibim.Sdk;

/// <summary>
/// Wraps LLM client objects (e.g., OpenAI client) to route traffic through the AIBIM security proxy.
/// Uses reflection to set the base URL on known client types.
/// </summary>
public static class AibimProxy
{
    private static readonly ConcurrentDictionary<int, OriginalState> WrappedClients = new();

    /// <summary>
    /// Wraps an LLM client to route all traffic through the AIBIM proxy.
    /// Supports OpenAI .NET SDK clients and any object with a settable BaseAddress or Endpoint property.
    /// </summary>
    /// <param name="client">The LLM client instance to wrap.</param>
    /// <param name="options">AIBIM proxy connection options.</param>
    /// <exception cref="ArgumentNullException">If client or options is null.</exception>
    /// <exception cref="AibimException">If the client type cannot be wrapped.</exception>
    public static void Wrap(object client, AibimOptions options)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(options);

        var key = RuntimeHelpers.GetHashCode(client);

        if (WrappedClients.ContainsKey(key))
        {
            throw new AibimException("Client is already wrapped by AIBIM proxy.");
        }

        var proxyUri = new Uri(options.Url.TrimEnd('/'));
        var clientType = client.GetType();

        // Strategy 1: Look for a settable "BaseAddress" property (Uri type)
        var baseAddressProp = FindSettableProperty(clientType, "BaseAddress", typeof(Uri));
        if (baseAddressProp is not null)
        {
            var original = (Uri?)baseAddressProp.GetValue(client);
            WrappedClients[key] = new OriginalState(baseAddressProp, original, options);
            baseAddressProp.SetValue(client, proxyUri);
            TrySetApiKeyHeader(client, clientType, options.ApiKey);
            return;
        }

        // Strategy 2: Look for a settable "Endpoint" property (Uri type)
        var endpointProp = FindSettableProperty(clientType, "Endpoint", typeof(Uri));
        if (endpointProp is not null)
        {
            var original = (Uri?)endpointProp.GetValue(client);
            WrappedClients[key] = new OriginalState(endpointProp, original, options);
            endpointProp.SetValue(client, proxyUri);
            TrySetApiKeyHeader(client, clientType, options.ApiKey);
            return;
        }

        // Strategy 3: Look for a private/internal field named "_endpoint" or "_baseUri" (common in OpenAI SDK)
        var endpointField = FindField(clientType, "_endpoint")
                         ?? FindField(clientType, "_baseUri")
                         ?? FindField(clientType, "_baseUrl");
        if (endpointField is not null && endpointField.FieldType == typeof(Uri))
        {
            var original = (Uri?)endpointField.GetValue(client);
            WrappedClients[key] = new OriginalState(endpointField, original, options);
            endpointField.SetValue(client, proxyUri);
            TrySetApiKeyHeader(client, clientType, options.ApiKey);
            return;
        }

        // Strategy 4: Look for string-typed base URL property
        var baseUrlProp = FindSettableProperty(clientType, "BaseUrl", typeof(string))
                       ?? FindSettableProperty(clientType, "BaseUri", typeof(string));
        if (baseUrlProp is not null)
        {
            var original = (string?)baseUrlProp.GetValue(client);
            WrappedClients[key] = new OriginalState(baseUrlProp, original, options);
            baseUrlProp.SetValue(client, options.Url.TrimEnd('/'));
            TrySetApiKeyHeader(client, clientType, options.ApiKey);
            return;
        }

        throw new AibimException(
            $"Cannot wrap client of type '{clientType.FullName}'. " +
            "No settable BaseAddress, Endpoint, BaseUrl, or known internal field found. " +
            "Use AibimGuard for direct analysis instead.");
    }

    /// <summary>
    /// Removes AIBIM proxy wrapping and restores the client's original base URL.
    /// </summary>
    /// <param name="client">The wrapped client to unwrap.</param>
    /// <exception cref="ArgumentNullException">If client is null.</exception>
    /// <exception cref="AibimException">If the client is not currently wrapped.</exception>
    public static void Unwrap(object client)
    {
        ArgumentNullException.ThrowIfNull(client);

        var key = RuntimeHelpers.GetHashCode(client);

        if (!WrappedClients.TryRemove(key, out var state))
        {
            throw new AibimException("Client is not wrapped by AIBIM proxy.");
        }

        if (state.Member is PropertyInfo prop)
        {
            prop.SetValue(client, state.OriginalValue);
        }
        else if (state.Member is FieldInfo field)
        {
            field.SetValue(client, state.OriginalValue);
        }
    }

    /// <summary>
    /// Checks whether the given client is currently wrapped by the AIBIM proxy.
    /// </summary>
    /// <param name="client">The client to check.</param>
    /// <returns>True if the client is wrapped, false otherwise.</returns>
    public static bool IsWrapped(object client)
    {
        ArgumentNullException.ThrowIfNull(client);
        var key = RuntimeHelpers.GetHashCode(client);
        return WrappedClients.ContainsKey(key);
    }

    private static PropertyInfo? FindSettableProperty(Type type, string name, Type propertyType)
    {
        return type.GetProperty(
            name,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
            is { CanWrite: true } prop && prop.PropertyType.IsAssignableFrom(propertyType)
            ? prop
            : null;
    }

    private static FieldInfo? FindField(Type type, string name)
    {
        var t = type;
        while (t is not null)
        {
            var field = t.GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            if (field is not null)
                return field;
            t = t.BaseType;
        }
        return null;
    }

    private static void TrySetApiKeyHeader(object client, Type clientType, string apiKey)
    {
        // Attempt to find and configure an HttpClient within the LLM client to pass the AIBIM API key.
        // This is best-effort — many clients handle auth internally.
        var httpClientProp = clientType.GetProperty(
            "HttpClient",
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        if (httpClientProp?.GetValue(client) is HttpClient httpClient)
        {
            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("X-AIBIM-Key", apiKey);
        }
    }

    private sealed record OriginalState(MemberInfo Member, object? OriginalValue, AibimOptions Options);
}
