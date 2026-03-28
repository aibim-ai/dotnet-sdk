using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Aibim.Sdk.WebSocket;

/// <summary>
/// Real-time WebSocket client for receiving AIBIM security alerts as they occur.
/// </summary>
public sealed class AlertsWebSocket : IAsyncDisposable
{
    private readonly Uri _wsUri;
    private readonly string? _apiKey;
    private ClientWebSocket? _ws;

    /// <summary>
    /// Creates a new alerts WebSocket client.
    /// </summary>
    /// <param name="baseUrl">Base URL of the AIBIM server (http/https will be converted to ws/wss).</param>
    /// <param name="apiKey">Optional API key for authentication.</param>
    public AlertsWebSocket(string baseUrl, string? apiKey = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUrl);

        var normalized = baseUrl.TrimEnd('/');
        normalized = normalized
            .Replace("https://", "wss://", StringComparison.OrdinalIgnoreCase)
            .Replace("http://", "ws://", StringComparison.OrdinalIgnoreCase);

        if (!normalized.StartsWith("ws://", StringComparison.OrdinalIgnoreCase)
            && !normalized.StartsWith("wss://", StringComparison.OrdinalIgnoreCase))
        {
            normalized = $"wss://{normalized}";
        }

        _wsUri = new Uri($"{normalized}/ws/alerts");
        _apiKey = apiKey;
    }

    /// <summary>
    /// Connects to the AIBIM WebSocket alerts endpoint.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    public async Task ConnectAsync(CancellationToken ct = default)
    {
        _ws = new ClientWebSocket();

        if (!string.IsNullOrEmpty(_apiKey))
        {
            _ws.Options.SetRequestHeader("Authorization", $"Bearer {_apiKey}");
        }

        await _ws.ConnectAsync(_wsUri, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Listens for incoming alert messages. Yields each alert as a <see cref="JsonElement"/>.
    /// This method runs until the connection is closed or the cancellation token is triggered.
    /// </summary>
    /// <param name="ct">Cancellation token to stop listening.</param>
    /// <returns>An async enumerable of alert JSON messages.</returns>
    public async IAsyncEnumerable<JsonElement> ListenAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        if (_ws is null || _ws.State != WebSocketState.Open)
        {
            throw new InvalidOperationException("WebSocket is not connected. Call ConnectAsync first.");
        }

        var buffer = new byte[4096];
        var messageBuffer = new MemoryStream();

        while (_ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
        {
            WebSocketReceiveResult result;
            try
            {
                result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                yield break;
            }
            catch (WebSocketException)
            {
                yield break;
            }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await _ws.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None)
                    .ConfigureAwait(false);
                yield break;
            }

            if (result.MessageType == WebSocketMessageType.Text)
            {
                messageBuffer.Write(buffer, 0, result.Count);

                if (result.EndOfMessage)
                {
                    var json = Encoding.UTF8.GetString(messageBuffer.ToArray());
                    messageBuffer.SetLength(0);

                    JsonElement element;
                    try
                    {
                        using var doc = JsonDocument.Parse(json);
                        element = doc.RootElement.Clone();
                    }
                    catch (JsonException)
                    {
                        continue;
                    }

                    yield return element;
                }
            }
        }
    }

    /// <summary>
    /// Closes the WebSocket connection and releases resources.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_ws is not null)
        {
            if (_ws.State == WebSocketState.Open)
            {
                try
                {
                    await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None)
                        .ConfigureAwait(false);
                }
                catch (WebSocketException)
                {
                    // Already closed or faulted
                }
            }

            _ws.Dispose();
            _ws = null;
        }
    }
}
