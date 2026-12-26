using MCP_CampusApp.Clients;
using MCP_CampusApp.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IRiseApiClient, FakeRiseApiClient>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<LessonTools>();

var app = builder.Build();

app.MapMcp("/mcp");

app.Run();