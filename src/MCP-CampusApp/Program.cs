using MCP_CampusApp.Clients;
using MCP_CampusApp.Tools;
using ModelContextProtocol.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// HttpClient that always talks to Campus App.
builder.Services.AddHttpClient<IRiseApiClient, RiseApiClient>(client =>
    client.BaseAddress = new Uri("https://localhost:5001"));

// Tells MCP clients where to sign in.
builder.Services
    .AddAuthentication(McpAuthenticationDefaults.AuthenticationScheme)
    .AddMcp(options => options.ResourceMetadata = new()
    {
        AuthorizationServers = { "https://localhost:5001" }
    });

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<LessonTools>();

var app = builder.Build();

app.MapMcp("/mcp");

app.Run();