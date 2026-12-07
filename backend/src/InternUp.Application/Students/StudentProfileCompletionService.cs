using System.Text.Json;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;

namespace InternUp.Application.Students;

public sealed class StudentProfileCompletionService(IStudentProfileCompletionRepository repository) : IStudentProfileCompletionUseCases
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<StudentProfileCompletionDto?> GetCompletionAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await repository.GetSnapshotAsync(userId, cancellationToken);
        if (profile is null) return null;

        using var details = ReadDetails(profile.DetailsJson);
        var technicalSkills = ReadList(details, "technicalSkills");
        var softSkills = ReadList(details, "softSkills");
        var languages = ReadObjectNames(details, "languages");
        var photo = Read(details, "photo");
        var studyYear = FirstNonEmpty(profile.StudyYear, Read(details, "studyYear"));
        var graduationYear = FirstNonEmpty(profile.GraduationYear, Read(details, "graduationYear"));
        var gpa = FirstNonEmpty(profile.Gpa, Read(details, "gpa"));
        var firstName = FirstNonEmpty(profile.FirstName, Read(details, "firstName"));
        var lastName = FirstNonEmpty(profile.LastName, Read(details, "lastName"));
        var phone = FirstNonEmpty(profile.Phone, Read(details, "phone"));
        var city = FirstNonEmpty(profile.City, Read(details, "city"));
        var country = FirstNonEmpty(profile.Country, Read(details, "country"));
        var university = FirstNonEmpty(profile.University, Read(details, "university"));
        var faculty = FirstNonEmpty(profile.Faculty, Read(details, "faculty"));
        var major = FirstNonEmpty(profile.Major, Read(details, "studyProgram"), Read(details, "major"));
        var cv = FirstNonEmpty(profile.Cv, ReadNested(details, "documents", "cv"));
        var transcript = FirstNonEmpty(profile.Transcript, ReadNested(details, "documents", "transcript"));

        var sections = new[]
        {
            new ProfileSection("personal", "Të dhënat personale", new[]
            {
                Field("Emri dhe mbiemri", !string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName), 5, "Kontrollo që emri dhe mbiemri të shfaqen saktë.", "Shiko të dhënat"),
                Field("Adresa elektronike", !string.IsNullOrWhiteSpace(profile.Email), 2, "Shto adresën elektronike të kontaktit.", "Shiko të dhënat"),
                Field("Numri i telefonit", !string.IsNullOrWhiteSpace(phone), 4, "Shto një numër ku mund të të kontaktojnë.", "Shiko të dhënat"),
                Field("Qyteti dhe shteti", !string.IsNullOrWhiteSpace(city) && !string.IsNullOrWhiteSpace(country), 4, "Plotëso qytetin dhe shtetin.", "Shiko të dhënat"),
                Field("Fotografia", !string.IsNullOrWhiteSpace(photo), 5, "Shto fotografinë e profilit.", "Shto foto"),
            }),
            new ProfileSection("academic", "Të dhënat akademike", new[]
            {
                Field("Universiteti", !string.IsNullOrWhiteSpace(university), 7, "Zgjidh universitetin ku studion.", "Shiko të dhënat"),
                Field("Fakulteti", !string.IsNullOrWhiteSpace(faculty), 5, "Plotëso fakultetin.", "Shiko të dhënat"),
                Field("Drejtimi i studimeve", !string.IsNullOrWhiteSpace(major), 5, "Plotëso drejtimin e studimeve.", "Shiko të dhënat"),
                Field("Viti i studimeve", !string.IsNullOrWhiteSpace(studyYear), 5, "Zgjidh vitin aktual të studimeve.", "Plotëso studimet"),
                Field("Viti i diplomimit", !string.IsNullOrWhiteSpace(graduationYear), 4, "Shto vitin e pritshëm të diplomimit.", "Plotëso studimet"),
                Field("Mesatarja e notave", !string.IsNullOrWhiteSpace(gpa), 4, "Shto mesataren e notave.", "Plotëso studimet"),
            }),
            new ProfileSection("skills", "Aftësitë dhe kualifikimet", new[]
            {
                Field("Aftësitë teknike", technicalSkills.Count > 0, 8, "Shto aftësitë teknike që zotëron.", "Shto aftësi"),
                Field("Aftësitë ndërpersonale", softSkills.Count > 0, 7, "Shto aftësitë ndërpersonale.", "Shto aftësi"),
            }),
            new ProfileSection("languages", "Gjuhët", new[]
            {
                Field("Të paktën një gjuhë", languages.Count > 0, 5, "Shto gjuhët që flet dhe nivelin përkatës.", "Shto gjuhë"),
            }),
            new ProfileSection("links", "Lidhjet profesionale", new[]
            {
                Field("LinkedIn", !string.IsNullOrWhiteSpace(ReadNested(details, "links", "linkedin")), 2, "Shto lidhjen e profilit në LinkedIn.", "Shto lidhjen"),
                Field("GitHub", !string.IsNullOrWhiteSpace(FirstNonEmpty(profile.Github, ReadNested(details, "links", "github"), Read(details, "github"))), 2, "Shto lidhjen e GitHub-it.", "Shto lidhjen"),
                Field("Portofoli", !string.IsNullOrWhiteSpace(FirstNonEmpty(profile.Portfolio, ReadNested(details, "links", "portfolio"), Read(details, "portfolio"))), 1, "Shto lidhjen e portofolit.", "Shto lidhjen"),
            }),
            new ProfileSection("documents", "Dokumentet", new[]
            {
                Field("CV-ja", !string.IsNullOrWhiteSpace(cv), 15, "Ngarko CV-në në format PDF.", "Ngarko CV"),
                Field("Letra e motivimit", !string.IsNullOrWhiteSpace(ReadNested(details, "documents", "coverLetter")), 1, "Shto një letër motivimi.", "Shto dokument"),
                Field("Certifikatat", !string.IsNullOrWhiteSpace(ReadNested(details, "documents", "certificates")), 2, "Ngarko certifikatat përkatëse.", "Shto dokument"),
                Field("Transkripta", !string.IsNullOrWhiteSpace(transcript), 2, "Ngarko transkriptën akademike.", "Shto dokument"),
            }),
            new ProfileSection("preferences", "Preferencat për praktikë", new[]
            {
                Field("Fusha e preferuar", !string.IsNullOrWhiteSpace(ReadNested(details, "preferences", "field")), 2, "Zgjidh fushën ku dëshiron të punosh.", "Plotëso preferencat"),
                Field("Mënyra e punës", !string.IsNullOrWhiteSpace(ReadNested(details, "preferences", "workType")), 1, "Zgjidh mënyrën e preferuar të punës.", "Plotëso preferencat"),
                Field("Data e fillimit", !string.IsNullOrWhiteSpace(ReadNested(details, "preferences", "startDate")), 1, "Shto datën kur mund të fillosh.", "Plotëso preferencat"),
                Field("Kohëzgjatja", !string.IsNullOrWhiteSpace(ReadNested(details, "preferences", "duration")), 1, "Zgjidh kohëzgjatjen e preferuar.", "Plotëso preferencat"),
            }),
        };

        var checklist = sections.Select(section =>
        {
            var completed = section.Fields.Where(field => field.Completed).ToList();
            return new StudentProfileCompletionSectionDto(
                section.Id,
                section.Label,
                completed.Count,
                section.Fields.Count,
                completed.Sum(field => field.Points),
                section.Fields.Sum(field => field.Points));
        }).ToList();

        var missing = sections.SelectMany(section => section.Fields
                .Where(field => !field.Completed)
                .Select(field => new { Section = section, Field = field }))
            .FirstOrDefault();
        var completionPercentage = checklist.Sum(section => section.Points);
        var completedSections = checklist.Where(section => section.CompletedFields == section.TotalFields).Select(section => section.Label).ToList();
        var missingSections = checklist.Where(section => section.CompletedFields < section.TotalFields).Select(section => section.Label).ToList();
        var suggestion = missing is null ? null : new StudentProfileCompletionSuggestionDto(
            missing.Section.Id, missing.Field.Title, missing.Field.Description, missing.Field.ActionLabel);

        return new StudentProfileCompletionDto(completionPercentage, completedSections, missingSections, checklist, suggestion);
    }

    private static ProfileField Field(string title, bool completed, int points, string description, string actionLabel) =>
        new(title, completed, points, description, actionLabel);

    private static string FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim() ?? string.Empty;

    private static JsonDocument ReadDetails(string? json)
    {
        try { return JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json); }
        catch (JsonException) { return JsonDocument.Parse("{}"); }
    }

    private static string Read(JsonDocument details, string key) =>
        details.RootElement.ValueKind == JsonValueKind.Object && details.RootElement.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;

    private static string ReadNested(JsonDocument details, string parent, string key) =>
        details.RootElement.ValueKind == JsonValueKind.Object && details.RootElement.TryGetProperty(parent, out var nested) &&
        nested.ValueKind == JsonValueKind.Object && nested.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;

    private static List<string> ReadList(JsonDocument details, string key)
    {
        try
        {
            return details.RootElement.ValueKind == JsonValueKind.Object && details.RootElement.TryGetProperty(key, out var value)
                ? value.Deserialize<List<string>>(JsonOptions)?.Where(item => !string.IsNullOrWhiteSpace(item)).ToList() ?? []
                : [];
        }
        catch (JsonException) { return []; }
    }

    private static List<string> ReadObjectNames(JsonDocument details, string key)
    {
        try
        {
            return details.RootElement.ValueKind == JsonValueKind.Object && details.RootElement.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.Array
                ? value.EnumerateArray().Where(item => item.ValueKind == JsonValueKind.Object && item.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String)
                    .Select(item => item.GetProperty("name").GetString() ?? string.Empty).Where(name => !string.IsNullOrWhiteSpace(name)).ToList()
                : [];
        }
        catch (JsonException) { return []; }
    }

    private sealed record ProfileField(string Title, bool Completed, int Points, string Description, string ActionLabel);
    private sealed record ProfileSection(string Id, string Label, IReadOnlyList<ProfileField> Fields);
}
