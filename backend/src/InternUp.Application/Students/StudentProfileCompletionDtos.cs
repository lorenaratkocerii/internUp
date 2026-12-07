namespace InternUp.Application.Students;

public sealed record StudentProfileCompletionDto(
    int CompletionPercentage,
    IReadOnlyList<string> CompletedSections,
    IReadOnlyList<string> MissingSections,
    IReadOnlyList<StudentProfileCompletionSectionDto> Checklist,
    StudentProfileCompletionSuggestionDto? NextSuggestion);

public sealed record StudentProfileCompletionSectionDto(
    string Id,
    string Label,
    int CompletedFields,
    int TotalFields,
    int Points,
    int TotalPoints);

public sealed record StudentProfileCompletionSuggestionDto(
    string SectionId,
    string Title,
    string Description,
    string ActionLabel);

public sealed record StudentProfileCompletionSnapshot(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string City,
    string Country,
    string University,
    string Faculty,
    string Major,
    string StudyYear,
    string GraduationYear,
    string Gpa,
    string Cv,
    string Transcript,
    string Github,
    string Portfolio,
    string DetailsJson);
