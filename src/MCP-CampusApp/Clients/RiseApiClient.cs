using System.Net;
using System.Net.Http.Headers;
using MCP_CampusApp.Models;
using ModelContextProtocol;

namespace MCP_CampusApp.Clients;

public sealed class RiseApiClient(HttpClient http, IConfiguration config) : IRiseApiClient
{
    public async Task<NextLesson> GetNextLessonAsync(CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/lessons/next");

        // Temporary: we paste the token in by hand until real login is in place.
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", config["Rise:AccessToken"]);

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

    // Only the fields we need from the API response.
    private sealed record ApiResult(ApiValue Value);
    private sealed record ApiValue(ApiLesson Lesson);
    private sealed record ApiLesson(string Name, DateTime Start, DateTime End, string LessonType,
        List<ApiClassroom> ClassroomDtos, List<string> TeacherNames);
    private sealed record ApiClassroom(string Name, ApiBuilding Building);
    private sealed record ApiBuilding(string Name);
}
