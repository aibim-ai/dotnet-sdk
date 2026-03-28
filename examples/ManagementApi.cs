// Example: Use AibimClient for tenant management, rules, and data operations.
//
// Usage: Add this file to a .NET console app project that references Aibim.Sdk.

using Aibim.Sdk;
using Aibim.Sdk.Models;

var baseUrl = Environment.GetEnvironmentVariable("AIBIM_URL") ?? "https://proxy.aibim.ai";
var apiKey = Environment.GetEnvironmentVariable("AIBIM_API_KEY") ?? "aibim-your-api-key";

var config = new AibimClientConfig
{
    BaseUrl = baseUrl,
    ApiKey = apiKey,
    Timeout = TimeSpan.FromSeconds(30),
    MaxRetries = 3,
};

using var client = new AibimClient(config);

// Health check.
try
{
    var health = await client.HealthAsync();
    Console.WriteLine($"Health: {string.Join(", ", health.Select(kv => $"{kv.Key}={kv.Value}"))}");
}
catch (Exception ex)
{
    Console.WriteLine($"Health check failed: {ex.Message}");
}

Console.WriteLine();

// Access sub-clients for specific operations.
// Each sub-client provides typed methods for its domain:
//
//   client.Auth    — Login, Register, Refresh, Validate, Me
//   client.Rules   — List, Create, Delete detection rules
//   client.Tenant  — Config, Detection mode, API keys, Usage
//   client.Data    — Events, Stats, Benchmarks, Compliance
//   client.Alerts  — List alerts, Rule management, Stats

Console.WriteLine("Sub-clients available:");
Console.WriteLine($"  Auth:    {client.Auth.GetType().Name}");
Console.WriteLine($"  Rules:   {client.Rules.GetType().Name}");
Console.WriteLine($"  Tenant:  {client.Tenant.GetType().Name}");
Console.WriteLine($"  Data:    {client.Data.GetType().Name}");
Console.WriteLine($"  Alerts:  {client.Alerts.GetType().Name}");
