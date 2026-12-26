using MCP_CampusApp.Models;

namespace MCP_CampusApp.Clients;

public sealed class FakeRiseApiClient : IRiseApiClient
{
    public Task<NextLesson> GetNextLessonAsync(CancellationToken ct)
    {
        var start = DateTime.Today.AddDays(1).AddHours(9);

        var lesson = new NextLesson(
            Name: "Business Analyse",
            Start: start,
            End: start.AddHours(2),
            LessonType: "Hoorcollege",
            Classrooms: ["B2.101"],
            TeacherNames: ["anneleen"],
            IsTestData: true);

        return Task.FromResult(lesson);
    }
}