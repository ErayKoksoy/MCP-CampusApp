using MCP_CampusApp.Models;

namespace MCP_CampusApp.Clients;

public interface IRiseApiClient
{
    Task<NextLesson> GetNextLessonAsync(CancellationToken ct);
}