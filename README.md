# MCP Server Demo on Kestrel (ASP.NET Core)

This is a complete, production-oriented starter for a **Model Context Protocol (MCP) Server** built with the official C# SDK and hosted on **Kestrel** via ASP.NET Core.

## What is MCP?

The **Model Context Protocol** is an open standard (backed by Microsoft/Anthropic collaboration in the C# SDK) that lets applications expose tools, resources, prompts, and context to Large Language Models in a secure, structured way. 

Instead of custom function-calling implementations per LLM, MCP provides a common protocol. Your server can power AI agents with real capabilities (database queries, XRPL interactions, privacy-preserving computations, business logic, etc.).

## Why Kestrel + ASP.NET Core?

- Kestrel is the high-performance, cross-platform web server built into ASP.NET Core.
- The `ModelContextProtocol.AspNetCore` package integrates seamlessly.
- You get the full power of ASP.NET Core: DI, middleware, auth, OpenTelemetry, rate limiting, SignalR (for advanced sessions), health checks, etc. **alongside** your MCP endpoint.
- Excellent for cloud (Azure Container Apps, AKS), containers, Windows/Linux, and hybrid deployments.
- You can run regular REST/gRPC APIs + MCP tools from the **same process**.

## Project Structure

```
McpServerDemo/
├── McpServerDemo.csproj
├── Program.cs              # Kestrel config + MCP registration + middleware
├── Tools/
│   ├── DemoTools.cs        # Sample tools (time, reverse, UUID, secure sum)
│   └── UtilityTools.cs     # Server info, echo, environment
└── README.md
```

## How to Build & Run

1. **Prerequisites**
   - .NET 8 or .NET 10 SDK (recommended .NET 10 for latest features)

2. **Restore & Run**
   ```bash
   cd McpServerDemo
   dotnet restore
   dotnet run
   ```

3. **Test the server**
   - Health: http://localhost:8080/health
   - MCP endpoint: http://localhost:8080/mcp  (MCP clients connect here)

The server listens on port **8080** by default (configurable in `Program.cs`).

## Adding Your Own Tools

Create a new class in `Tools/`:

```csharp
using ModelContextProtocol.Server;
using System.ComponentModel;

public class MyBusinessTools
{
    [McpServerTool]
    [Description("Your tool description for the LLM")]
    public async Task<string> MyToolAsync(
        [Description("Parameter description")] string param1,
        CancellationToken cancellationToken = default)
    {
        // Your logic here (call DB, XRPL, external APIs, MPC computation, etc.)
        return "result";
    }
}
```

Then register it in `Program.cs`:

```csharp
builder.Services
    .AddMcpServer()
    .WithHttpTransport(...)
    .WithTools<MyBusinessTools>();   // Add this
```

**Pro tips**:
- Use dependency injection in tools (constructor injection works).
- For long-running or stateful interactions, explore MCP sessions / sampling.
- Add `[Authorize]` or custom middleware for security.
- Use `WithToolsFromAssembly()` to auto-discover all tools.

## Production Considerations (Kestrel + MCP)

- **HTTPS**: Uncomment the HTTPS listener in `Program.cs` and supply a proper certificate (or use Azure Key Vault / cert-manager).
- **Authentication/Authorization**: MCP supports identity assertion; integrate ASP.NET Core Identity, JWT, or OAuth.
- **Rate Limiting & Security**: Leverage Kestrel limits + ASP.NET Core rate limiting middleware. Validate all tool inputs.
- **Observability**: Add OpenTelemetry for traces/metrics/logs (Kestrel + MCP calls).
- **Scaling**: Stateless HTTP transport scales horizontally easily. For stateful sessions, consider Redis-backed session storage or sticky sessions.
- **Deployment**:
  - Docker + Azure Container Apps (great for remote MCP servers)
  - Kubernetes with Ingress
  - IIS (Windows) – Kestrel still runs behind IIS as reverse proxy
  - Linux systemd service

## Extending for Your Use Cases (Everwood / Privacy / XRPL)

This architecture is ideal for:
- Exposing **XRPL queries or transaction tools** to AI agents safely.
- **Privacy-preserving computations** (wrap ZK proofs, PSI, or MPC primitives as tools).
- Internal tools for your "Beard vs Beast" production pipeline or Nearify backend.
- Secure aggregation / analytics without exposing raw data.

You can combine this with your existing Everwood projects (e.g., inject XRPL client services into tools).

## Next Steps & Resources

- Official C# SDK: https://github.com/modelcontextprotocol/csharp-sdk
- Getting Started & samples: https://csharp.sdk.modelcontextprotocol.io/
- ASP.NET Community Standup on MCP + ASP.NET Core (highly recommended watch)
- Test with Claude Desktop or other MCP clients (switch between stdio and HTTP transports as needed).

## License / Notes

This is a starter template. Adapt it freely for your Everwood Technologies projects.

Built with ❤️ for high-performance, secure AI-integrated systems on .NET + Kestrel.

---

**Run it, connect an MCP client, and start giving your AI agents real superpowers.**