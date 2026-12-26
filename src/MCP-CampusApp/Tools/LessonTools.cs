using System.ComponentModel;
using MCP_CampusApp.Clients;
using MCP_CampusApp.Models;
using ModelContextProtocol.Server;

namespace MCP_CampusApp.Tools;

[McpServerToolType]
public sealed class LessonTools(IRiseApiClient riseApiClient)
{
    [McpServerTool(Name = "get_next_lesson")]
    [Description("Geeft de eerstvolgende les van de ingelogde student, met tijdstip, lokaal en docent. Gebruik dit bij vragen zoals 'wanneer heb ik mijn volgende les?' of 'waar moet ik straks zijn?'.")]
    public Task<NextLesson> GetNextLesson(CancellationToken ct) => 
        riseApiClient.GetNextLessonAsync(ct);
}