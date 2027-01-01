using System.Net;
using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using MCP_CampusApp.Models;
using ModelContextProtocol;

namespace MCP_CampusApp.Clients;

public sealed class RiseApiClient(HttpClient http, IConfiguration config,
    IHttpContextAccessor context) : IRiseApiClient
{
    public async Task<NextLesson> GetNextLessonAsync(CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/lessons/next");

        // Use a token that was swapped just for Campus App.
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", await ExchangeTokenAsync(ct));

        using var response = await http.SendAsync(request, ct);

        // McpException messages reach the AI, so it can tell the user what's wrong.
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new McpException("Token is missing or expired. Please sign in again.");
        if (!response.IsSuccessStatusCode)
            throw new McpException($"Campus App returned {(int)response.StatusCode}.");

        var body = await response.Content.ReadFromJsonAsync<ApiResult>(ct);
        var lesson = body!.Value.Lesson;

        return new NextLesson(
            lesson.Name,
            lesson.Start,
            lesson.End,
            lesson.LessonType,
            lesson.ClassroomDtos.Select(c => $"{c.Name} ({c.Building.Name})").ToList(),
            lesson.TeacherNames,
            IsTestData: false);
    }

    // Swap the user's token for one we can use on Campus App.
    private async Task<string> ExchangeTokenAsync(CancellationToken ct)
    {
        // The token the MCP client sent us. JwtBearer already checked it.
        var header = context.HttpContext!.Request.Headers.Authorization.ToString();
        var userToken = AuthenticationHeaderValue.Parse(header).Parameter!;

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:token-exchange",
            ["client_id"] = "http://localhost:5100/mcp",
            ["client_secret"] = config["Rise:ClientSecret"]!,
            ["subject_token"] = userToken,
            ["subject_token_type"] = "urn:ietf:params:oauth:token-type:access_token"
        });

        using var response = await http.PostAsync("/connect/token", form, ct);
        if (!response.IsSuccessStatusCode)
            throw new McpException("Could not get a token for Campus App. Please sign in again.");

        var body = await response.Content.ReadFromJsonAsync<TokenResponse>(ct);
        return body!.AccessToken;
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken);

    // Only the fields we need from the API response.
    private sealed record ApiResult(ApiValue Value);
    private sealed record ApiValue(ApiLesson Lesson);
    private sealed record ApiLesson(string Name, DateTime Start, DateTime End, string LessonType,
        List<ApiClassroom> ClassroomDtos, List<string> TeacherNames);
    private sealed record ApiClassroom(string Name, ApiBuilding Building);
    private sealed record ApiBuilding(string Name);
}
