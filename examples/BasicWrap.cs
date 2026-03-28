// Example: Wrap an LLM client to route traffic through AIBIM proxy.
//
// Usage: Add this file to a .NET console app project that references Aibim.Sdk.
//   dotnet run

using Aibim.Sdk;
using Aibim.Sdk.Models;

// Simulated LLM client with a BaseAddress property.
var llmClient = new HttpClient
{
    BaseAddress = new Uri("https://api.openai.com")
};

Console.WriteLine($"Original BaseAddress: {llmClient.BaseAddress}");

// Wrap the client to route through AIBIM proxy.
var options = new AibimOptions
{
    Url = Environment.GetEnvironmentVariable("AIBIM_URL") ?? "https://proxy.aibim.ai",
    ApiKey = Environment.GetEnvironmentVariable("AIBIM_API_KEY") ?? "aibim-your-api-key",
};

AibimProxy.Wrap(llmClient, options);
Console.WriteLine($"Wrapped BaseAddress: {llmClient.BaseAddress}");
Console.WriteLine($"IsWrapped: {AibimProxy.IsWrapped(llmClient)}");

// All HTTP requests through llmClient now flow through the AIBIM proxy.
// The proxy inspects, scores, and optionally blocks malicious content.

// When done, unwrap to restore the original URL.
AibimProxy.Unwrap(llmClient);
Console.WriteLine($"Restored BaseAddress: {llmClient.BaseAddress}");
Console.WriteLine($"IsWrapped: {AibimProxy.IsWrapped(llmClient)}");
