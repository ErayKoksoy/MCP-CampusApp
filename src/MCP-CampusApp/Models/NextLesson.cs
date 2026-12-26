namespace MCP_CampusApp.Models;

public sealed record NextLesson(
    string Name,
    DateTime Start,
    DateTime End,
    string LessonType,
    IReadOnlyList<string> Classrooms,
    IReadOnlyList<string> TeacherNames,
    bool IsTestData);