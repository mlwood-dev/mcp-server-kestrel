using ModelContextProtocol.Server;
using McpServerDemo.Tools;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Kestrel Configuration (the foundation)
// ============================================
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    // Listen on all interfaces, port 8080 for HTTP (or configure HTTPS)
    serverOptions.Listen(IPAddress.Any, 8080);
    
    // Example: Add HTTPS endpoint (uncomment and provide cert for production)
    // serverOptions.Listen(IPAddress.Any, 8443, listenOptions =>
    // {
    //     listenOptions.UseHttps("certificate.pfx", "your-password");
    //     listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2;
    // });

    // Performance & security limits (important for production MCP servers)
    serverOptions.Limits.MaxConcurrentConnections = 100;
    serverOptions.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // 10 MB
    serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
});

// ============================================
// MCP Server Setup (Model Context Protocol)
// ============================================
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options =>
    {
        // Stateless mode is often recommended for simpler scaling
        // See SDK docs for sessions, sampling, elicitation if you need server->client
        options.Stateless = true;
    })
    // Register tools - you can use multiple WithTools<T> or WithToolsFromAssembly()
    .WithTools<DemoTools>()
    .WithTools<UtilityTools>();

// Optional: Add other ASP.NET services (auth, CORS, OpenTelemetry, etc.)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// Middleware pipeline - MCP works alongside your regular endpoints
app.UseCors();

// Map the MCP endpoint (this is where MCP clients connect)
app.MapMcp("/mcp");

// Optional: Health check or info endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", server = "MCP + Kestrel", time = DateTimeOffset.UtcNow }))
   .WithName("HealthCheck");

app.MapGet("/", () => Results.Redirect("/health"));

Console.WriteLine("MCP Server starting on Kestrel...");
Console.WriteLine("MCP endpoint: http://localhost:8080/mcp");
Console.WriteLine("Health: http://localhost:8080/health");

app.Run();