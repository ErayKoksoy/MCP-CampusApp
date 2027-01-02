using System.Text.Json;

namespace MCP_CampusApp.Clients;

public interface IRiseApiClient
{
    // The same for everyone, no token needed.
    Task<JsonElement> GetPublicAsync(string path, CancellationToken ct);
    // Data of the signed-in student.
    Task<JsonElement> GetPersonalAsync(string path, CancellationToken ct);
}
