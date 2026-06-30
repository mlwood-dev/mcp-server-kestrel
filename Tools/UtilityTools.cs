using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace McpServerDemo.Tools;

/// <summary>
/// Additional utility tools. You can split tools across multiple classes
/// and register them all with .WithTools<T>() calls.
/// </summary>
public class UtilityTools
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [McpServerTool]
    [Description("Returns detailed information about this MCP server, its capabilities, and the underlying Kestrel host.")]
    public object GetServerInfo()
    {
        return new
        {
            serverName = "Everwood MCP Demo Server",
            version = "1.0.0",
            protocol = "Model Context Protocol (MCP)",
            hosting = "ASP.NET Core + Kestrel",
            timestamp = DateTimeOffset.UtcNow,
            capabilities = new[]
            {
                "Tools (this demo exposes several)",
                "HTTP Transport (stateless)",
                "Extensible with more tools/resources/prompts"
            },
            note = "This server runs on Kestrel and can be extended with authentication, rate limiting, observability, and custom business logic."
        };
    }

    [McpServerTool]
    [Description("Echoes back the input payload as JSON. Useful for testing serialization and complex object handling.")]
    public string EchoJson(
        [Description("Any JSON-serializable object or primitive to echo")] object payload)
    {
        try
        {
            return JsonSerializer.Serialize(payload, JsonOptions);
        }
        catch
        {
            return JsonSerializer.Serialize(new { echoed = payload?.ToString() }, JsonOptions);
        }
    }

    [McpServerTool]
    [Description("Returns the current server environment details (safe subset). Demonstrates exposing controlled runtime info to AI agents.")]
    public object GetEnvironmentInfo()
    {
        return new
        {
            machineName = Environment.MachineName,
            osVersion = Environment.OSVersion.ToString(),
            processorCount = Environment.ProcessorCount,
            dotNetVersion = Environment.Version.ToString(),
            workingSet = Environment.WorkingSet,
            is64Bit = Environment.Is64BitProcess,
            currentDirectory = Environment.CurrentDirectory
        };
    }
}