using System.ComponentModel;
using System.Text.Json;
using MCP_CampusApp.Clients;
using ModelContextProtocol.Server;

namespace MCP_CampusApp.Tools;

// Information about the signed-in student. Campus App reads who that is from the token.
[McpServerToolType]
public sealed class StudentTools(IRiseApiClient campusApp)
{
    [McpServerTool(Name = "get_next_lesson", ReadOnly = true)]
    [Description("Geeft de eerstvolgende les van de ingelogde student, met tijdstip, lokaal en docent. Gebruik dit bij vragen zoals 'wanneer heb ik mijn volgende les?' of 'waar moet ik straks zijn?'.")]
    public Task<JsonElement> GetNextLesson(CancellationToken ct) =>
        campusApp.GetPersonalAsync("/api/lessons/next", ct);

    [McpServerTool(Name = "get_week_schedule", ReadOnly = true)]
    [Description("Geeft het lesrooster van de ingelogde student voor een hele week (maandag tot zondag).")]
    public Task<JsonElement> GetWeekSchedule(
        [Description("Een dag in de gewenste week. Leeg = deze week.")] DateOnly? date = null,
        CancellationToken ct = default)
    {
        var day = date ?? DateOnly.FromDateTime(DateTime.Today);
        // Go back to the Monday of that week.
        var monday = day.AddDays(-(((int)day.DayOfWeek + 6) % 7));

        return campusApp.GetPersonalAsync(
            $"/api/lessons?startDate={monday:yyyy-MM-dd}&endDate={monday.AddDays(7):yyyy-MM-dd}", ct);
    }

    [McpServerTool(Name = "get_deadlines", ReadOnly = true)]
    [Description("Geeft de deadlines van de ingelogde student.")]
    public Task<JsonElement> GetDeadlines(
        [Description("Zoekwoord, bv. de naam van een vak")] string? search = null,
        [Description("Vanaf deze datum. Leeg = vandaag.")] DateOnly? startDate = null,
        [Description("Tot en met deze datum")] DateOnly? endDate = null,
        CancellationToken ct = default)
    {
        var from = startDate ?? DateOnly.FromDateTime(DateTime.Today);
        var path = $"/api/deadlines?{Query.List(search)}&startDate={from:yyyy-MM-dd}";
        if (endDate is not null)
            path += $"&endDate={endDate:yyyy-MM-dd}";

        return campusApp.GetPersonalAsync(path, ct);
    }

    [McpServerTool(Name = "get_notifications", ReadOnly = true)]
    [Description("Geeft de laatste meldingen van de ingelogde student, met of ze al gelezen zijn.")]
    public Task<JsonElement> GetNotifications(CancellationToken ct) =>
        campusApp.GetPersonalAsync("/api/notifications/mine", ct);

    [McpServerTool(Name = "get_absences", ReadOnly = true)]
    [Description("Geeft de docenten die nu als afwezig staan.")]
    public Task<JsonElement> GetAbsences(CancellationToken ct) =>
        campusApp.GetPersonalAsync($"/api/absences/{DateTime.Today:yyyy-MM-dd}", ct);
}
