// Example: Subscribe to real-time AIBIM security alerts via WebSocket.
//
// Usage: Add this file to a .NET console app project that references Aibim.Sdk.

using Aibim.Sdk.WebSocket;

var baseUrl = Environment.GetEnvironmentVariable("AIBIM_URL") ?? "https://proxy.aibim.ai";
var apiKey = Environment.GetEnvironmentVariable("AIBIM_API_KEY") ?? "aibim-your-api-key";

await using var ws = new AlertsWebSocket(baseUrl, apiKey);

Console.WriteLine("Connecting to AIBIM alerts WebSocket...");
await ws.ConnectAsync();
Console.WriteLine("Connected. Listening for alerts (Ctrl+C to stop)...");

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

await foreach (var alert in ws.ListenAsync(cts.Token))
{
    // Each alert is a System.Text.Json.JsonElement.
    Console.WriteLine($"[ALERT] {alert}");

    // Extract specific fields.
    if (alert.TryGetProperty("decision", out var decision))
    {
        Console.WriteLine($"  Decision: {decision.GetString()}");
    }
    if (alert.TryGetProperty("risk_score", out var score))
    {
        Console.WriteLine($"  Risk Score: {score.GetDouble():F2}");
    }
    if (alert.TryGetProperty("correlation_id", out var corrId))
    {
        Console.WriteLine($"  Correlation ID: {corrId.GetString()}");
    }
    if (alert.TryGetProperty("matched_rules", out var rules))
    {
        Console.WriteLine($"  Matched Rules: {rules}");
    }
    Console.WriteLine();
}

Console.WriteLine("WebSocket listener stopped.");
