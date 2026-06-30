using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpServerDemo.Tools;

/// <summary>
/// Sample MCP Tools demonstrating basic capabilities.
/// These tools become available to any MCP-compatible LLM client.
/// </summary>
public class DemoTools
{
    [McpServerTool]
    [Description("Returns the current UTC date and time in ISO 8601 format. Useful for time-sensitive operations or logging.")]
    public string GetCurrentUtcTime()
    {
        return DateTime.UtcNow.ToString("o");
    }

    [McpServerTool]
    [Description("Reverses the provided text string. A simple demonstration of input processing.")]
    public string ReverseText(
        [Description("The text to reverse")] string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var charArray = input.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    [McpServerTool]
    [Description("Generates a new cryptographically secure GUID/UUID. Can be used for correlation IDs, session tokens, etc.")]
    public string GenerateSecureUuid()
    {
        return Guid.NewGuid().ToString();
    }

    [McpServerTool]
    [Description("Performs a simple secure sum of two numbers without exposing intermediate logic (demo of computation).")]
    public double SecureSum(
        [Description("First number")] double a,
        [Description("Second number")] double b)
    {
        // In a real MPC scenario this could involve secret sharing, 
        // but here we demonstrate the tool interface.
        return a + b;
    }
}