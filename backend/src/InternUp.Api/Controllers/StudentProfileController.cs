using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/student/profile")]
[Produces("application/json")]
public sealed class StudentProfileController(InternUpDbContext db) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [HttpGet]
    public async Task<ActionResult<StudentProfileDto>> Get(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("student")) return StatusCode(StatusCodes.Status403Forbidden);
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();

        var profile = await db.StudentProfiles.AsNoTracking().SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (profile is null) return NotFound();
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        return Ok(ToDto(profile, email, await GetApprovalAsync(profile, email, cancellationToken)));
    }

    [HttpPut]
    public async Task<ActionResult<StudentProfileDto>> Update(UpdateStudentProfileRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("student")) return StatusCode(StatusCodes.Status403Forbidden);
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();

        var error = Validate(request);
        if (error is not null) return BadRequest(new { title = error });

        var profile = await db.StudentProfiles.SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (profile is null) return NotFound();

        var links = request.Links ?? new StudentLinks();
        var documents = request.Documents ?? new StudentDocuments();
        var details = ParseDetails(profile.DetailsJson);

        profile.StudyYear = request.StudyYear!.Trim();
        profile.GraduationYear = request.GraduationYear!.Trim();
        profile.Gpa = request.Gpa!.Trim();
        profile.Github = links.Github?.Trim() ?? "";
        profile.Portfolio = links.Portfolio?.Trim() ?? "";
        profile.Cv = documents.Cv?.Trim() ?? "";
        profile.Transcript = documents.Transcript?.Trim() ?? "";

        details["studyYear"] = profile.StudyYear;
        details["graduationYear"] = profile.GraduationYear;
        details["gpa"] = profile.Gpa;
        details["photo"] = request.Photo;
        details["technicalSkills"] = JsonSerializer.SerializeToNode(CleanList(request.TechnicalSkills), JsonOptions);
        details["softSkills"] = JsonSerializer.SerializeToNode(CleanList(request.SoftSkills), JsonOptions);
        details["languages"] = JsonSerializer.SerializeToNode(CleanLanguages(request.Languages), JsonOptions);
        details["links"] = JsonSerializer.SerializeToNode(links with
        {
            Linkedin = links.Linkedin?.Trim() ?? "",
            Github = profile.Github,
            Portfolio = profile.Portfolio,
        }, JsonOptions);
        details["documents"] = JsonSerializer.SerializeToNode(documents with
        {
            Cv = profile.Cv,
            CoverLetter = documents.CoverLetter?.Trim() ?? "",
            Certificates = documents.Certificates?.Trim() ?? "",
            Transcript = profile.Transcript,
        }, JsonOptions);
        details["preferences"] = JsonSerializer.SerializeToNode(request.Preferences ?? new StudentPreferences(), JsonOptions);
        profile.DetailsJson = details.ToJsonString(JsonOptions);

        await db.SaveChangesAsync(cancellationToken);
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        return Ok(ToDto(profile, email, await GetApprovalAsync(profile, email, cancellationToken)));
    }

    private async Task<bool?> GetApprovalAsync(StudentProfile profile, string email, CancellationToken cancellationToken)
    {
        var latest = await db.Set<StudentVerification>().AsNoTracking()
            .Where(verification => verification.StudentEmail == email)
            .OrderByDescending(verification => verification.SubmittedAt)
            .ThenBy(verification => verification.Id)
            .FirstOrDefaultAsync(cancellationToken);
        return latest is null
            ? Read<bool?>(ParseDetails(profile.DetailsJson), "approved", null)
            : latest.Status == VerificationStatus.Verified;
    }

    private static StudentProfileDto ToDto(StudentProfile profile, string email, bool? approved)
    {
        var details = ParseDetails(profile.DetailsJson);
        var links = Read(details, "links", new StudentLinks());
        var documents = Read(details, "documents", new StudentDocuments());

        return new StudentProfileDto(
            ReadStored(profile.FirstName, details, "firstName"), ReadStored(profile.LastName, details, "lastName"), email,
            ReadStored(profile.Phone, details, "phone"), ReadStored(profile.City, details, "city"), ReadStored(profile.Country, details, "country"),
            ReadStored(profile.University, details, "university"), ReadStored(profile.Faculty, details, "faculty"),
            ReadStored(profile.StudyProgram, details, "studyProgram", Read(details, "major", "")),
            profile.StudyYear.Length > 0 ? profile.StudyYear : Read(details, "studyYear", ""),
            profile.GraduationYear.Length > 0 ? profile.GraduationYear : Read(details, "graduationYear", ""),
            profile.Gpa.Length > 0 ? profile.Gpa : Read(details, "gpa", ""),
            Read(details, "photo", ""), Read(details, "technicalSkills", new List<string>()),
            Read(details, "softSkills", new List<string>()), Read(details, "languages", new List<StudentLanguage>()),
            links with { Github = links.Github.Length > 0 ? links.Github : profile.Github, Portfolio = links.Portfolio.Length > 0 ? links.Portfolio : profile.Portfolio },
            documents with { Cv = documents.Cv.Length > 0 ? documents.Cv : profile.Cv, Transcript = documents.Transcript.Length > 0 ? documents.Transcript : profile.Transcript },
            Read(details, "preferences", new StudentPreferences()), approved);
    }

    private static JsonObject ParseDetails(string? json)
    {
        try { return JsonNode.Parse(json ?? "{}") as JsonObject ?? new JsonObject(); }
        catch (JsonException) { return new JsonObject(); }
    }

    private static T Read<T>(JsonObject details, string key, T fallback)
    {
        try
        {
            var node = details[key];
            return node is null ? fallback : node.Deserialize<T>(JsonOptions)!;
        }
        catch (JsonException) { return fallback; }
    }

    private static string ReadStored(string columnValue, JsonObject details, string key, string fallback = "") =>
        string.IsNullOrWhiteSpace(columnValue) ? Read(details, key, fallback) : columnValue;

    private static List<string> CleanList(IEnumerable<string>? values) =>
        values?.Select(value => value.Trim()).Where(value => value.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [];

    private static List<StudentLanguage> CleanLanguages(IEnumerable<StudentLanguage>? languages) =>
        languages?.Where(language => !string.IsNullOrWhiteSpace(language.Name))
            .Select(language => new StudentLanguage(language.Name.Trim(), language.Level?.Trim() ?? ""))
            .ToList() ?? [];

    private static string? Validate(UpdateStudentProfileRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StudyYear) || request.StudyYear.Length > 40 ||
            string.IsNullOrWhiteSpace(request.GraduationYear) || request.GraduationYear.Length > 10 ||
            string.IsNullOrWhiteSpace(request.Gpa) || request.Gpa.Length > 30)
            return "Plotëso vitin e studimeve, vitin e diplomimit dhe mesataren e notave.";

        if (request.Photo?.Length > 4_000_000) return "Fotografia e profilit është shumë e madhe.";
        if (request.TechnicalSkills?.Count > 30 || request.SoftSkills?.Count > 30 || request.Languages?.Count > 20)
            return "Numri i aftësive ose gjuhëve e tejkalon kufirin e lejuar.";
        if (request.TechnicalSkills?.Any(value => value.Length > 80) == true || request.SoftSkills?.Any(value => value.Length > 80) == true ||
            request.Languages?.Any(language => language.Name.Length > 60 || language.Level?.Length > 40) == true)
            return "Një nga aftësitë ose gjuhët është shumë e gjatë.";

        var links = request.Links ?? new StudentLinks();
        var documents = request.Documents ?? new StudentDocuments();
        if (new[] { links.Linkedin, links.Github, links.Portfolio, documents.Cv, documents.CoverLetter, documents.Certificates, documents.Transcript }
            .Any(value => value?.Length > 500))
            return "Një nga lidhjet ose dokumentet është shumë e gjatë.";

        var preferences = request.Preferences ?? new StudentPreferences();
        if (new[] { preferences.Field, preferences.WorkType, preferences.StartDate, preferences.Duration }.Any(value => value?.Length > 100))
            return "Një nga preferencat e praktikës është shumë e gjatë.";
        return null;
    }

    public sealed record StudentProfileDto(
        string FirstName, string LastName, string Email, string Phone, string City, string Country,
        string University, string Faculty, string Major, string StudyYear, string GraduationYear, string Gpa,
        string Photo, List<string> TechnicalSkills, List<string> SoftSkills, List<StudentLanguage> Languages,
        StudentLinks Links, StudentDocuments Documents, StudentPreferences Preferences, bool? Approved);

    public sealed record UpdateStudentProfileRequest(
        string? StudyYear, string? GraduationYear, string? Gpa, string? Photo,
        List<string>? TechnicalSkills, List<string>? SoftSkills, List<StudentLanguage>? Languages,
        StudentLinks? Links, StudentDocuments? Documents, StudentPreferences? Preferences);

    public sealed record StudentLanguage(string Name, string? Level);
    public sealed record StudentLinks(string Linkedin = "", string Github = "", string Portfolio = "");
    public sealed record StudentDocuments(string Cv = "", string CoverLetter = "", string Certificates = "", string Transcript = "");
    public sealed record StudentPreferences(string Field = "", string WorkType = "", string StartDate = "", string Duration = "");
}
