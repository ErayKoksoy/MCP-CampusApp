using MCP_CampusApp;
using MCP_CampusApp.Clients;
using MCP_CampusApp.Tools;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ModelContextProtocol.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Lets our client read the incoming request, where the user's token is.
builder.Services.AddHttpContextAccessor();

// HttpClient that always talks to Campus App.
builder.Services.AddHttpClient<IRiseApiClient, RiseApiClient>(client =>
    client.BaseAddress = new Uri(CampusSettings.CampusApp));

// Check tokens from Campus App, and tell MCP clients where to sign in.
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = McpAuthenticationDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // Campus App tells us which key it signs with.
        options.Authority = CampusSettings.CampusApp;
        // Only accept access tokens meant for us.
        options.TokenValidationParameters.ValidAudience = CampusSettings.McpServer;
        options.TokenValidationParameters.ValidTypes = ["at+jwt"];
        // Default is 5 minutes of slack, too much for a 5 minute token.
        options.TokenValidationParameters.ClockSkew = TimeSpan.FromSeconds(30);
    })
    .AddMcp(options => options.ResourceMetadata = new()
    {
        AuthorizationServers = { CampusSettings.CampusApp + "/" },
        // Tell clients which rights to ask for.
        ScopesSupported =
        {
            CampusSettings.LessonsRead,
            CampusSettings.DeadlinesRead,
            CampusSettings.NotificationsRead,
            CampusSettings.AbsencesRead
        }
    });

builder.Services.AddAuthorization();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<StudentTools>()
    .WithTools<CampusTools>();

var app = builder.Build();

// No valid token, no access.
app.MapMcp("/mcp").RequireAuthorization();

app.Run();