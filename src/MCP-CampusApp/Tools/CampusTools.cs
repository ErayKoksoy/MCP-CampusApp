using System.ComponentModel;
using System.Text.Json;
using MCP_CampusApp.Clients;
using ModelContextProtocol.Server;

namespace MCP_CampusApp.Tools;

// Public information, the same for everyone.
[McpServerToolType]
public sealed class CampusTools(IRiseApiClient campusApp)
{
    [McpServerTool(Name = "get_menu", ReadOnly = true)]
    [Description("Geeft de resto's met hun menu. Gebruik dit bij vragen over eten.")]
    public Task<JsonElement> GetMenu(
        [Description("Exacte naam van een resto, gebouw of campus")] string? search = null,
        bool vegan = false,
        bool veggie = false,
        CancellationToken ct = default) =>
        campusApp.GetPublicAsync($"/api/restos?{Query.List(search)}&isVegan={vegan}&isVeggie={veggie}", ct);

    [McpServerTool(Name = "get_events", ReadOnly = true)]
    [Description("Geeft de komende evenementen.")]
    public Task<JsonElement> GetEvents(
        [Description("Zoekwoord in de titel")] string? search = null,
        CancellationToken ct = default) =>
        campusApp.GetPublicAsync($"/api/events?{Query.List(search)}", ct);

    [McpServerTool(Name = "get_news", ReadOnly = true)]
    [Description("Geeft het nieuws van de campus.")]
    public Task<JsonElement> GetNews(
        [Description("Zoekwoord in titel of auteur")] string? search = null,
        CancellationToken ct = default) =>
        campusApp.GetPublicAsync($"/api/news?{Query.List(search)}", ct);

    [McpServerTool(Name = "get_campus_info", ReadOnly = true)]
    [Description("Zonder ids: alle campussen. Met campusId: die campus. Met campusId en buildingId: dat gebouw.")]
    public Task<JsonElement> GetCampusInfo(
        int? campusId = null,
        int? buildingId = null,
        CancellationToken ct = default)
    {
        var path = (campusId, buildingId) switch
        {
            (null, _) => $"/api/campuses?{Query.List()}",
            (_, null) => $"/api/campus/{campusId}",
            _ => $"/api/campus/{campusId}/buildings/{buildingId}"
        };
        return campusApp.GetPublicAsync(path, ct);
    }

    [McpServerTool(Name = "get_departments", ReadOnly = true)]
    [Description("Geeft de departementen.")]
    public Task<JsonElement> GetDepartments(
        [Description("Zoekwoord")] string? search = null,
        CancellationToken ct = default) =>
        campusApp.GetPublicAsync($"/api/departments?{Query.List(search)}", ct);

    [McpServerTool(Name = "get_student_deals", ReadOnly = true)]
    [Description("Geeft de studentenkortingen.")]
    public Task<JsonElement> GetStudentDeals(
        [Description("Zoekwoord, bv. een winkel")] string? search = null,
        CancellationToken ct = default) =>
        // Without "Alle", Campus App only returns the category "Andere".
        campusApp.GetPublicAsync($"/api/studentdeals?{Query.List(search)}&promoCategory=Alle", ct);

    [McpServerTool(Name = "get_jobs", ReadOnly = true)]
    [Description("Geeft studentenjobs, stages en jobs.")]
    public Task<JsonElement> GetJobs(
        [Description("Zoekwoord, bv. een bedrijf")] string? search = null,
        CancellationToken ct = default) =>
        campusApp.GetPublicAsync($"/api/job?{Query.List(search)}", ct);

    [McpServerTool(Name = "get_student_clubs", ReadOnly = true)]
    [Description("Geeft de studentenclubs.")]
    public Task<JsonElement> GetStudentClubs(
        [Description("Zoekwoord")] string? search = null,
        CancellationToken ct = default) =>
        campusApp.GetPublicAsync($"/api/studentclubs?{Query.List(search)}", ct);
}
