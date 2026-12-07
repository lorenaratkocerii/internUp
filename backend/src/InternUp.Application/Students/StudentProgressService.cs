using System.Text.Json;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Enums;

namespace InternUp.Application.Students;

public sealed class StudentProgressService(IStudentProgressRepository students, TimeProvider timeProvider) : IStudentProgressUseCases
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<StudentProgressDto?> GetProgressAsync(Guid userId, CancellationToken cancellationToken)
    {
        var snapshot = await students.GetSnapshotAsync(userId, cancellationToken);
        if (snapshot is null) return null;

        using var details = ReadDetails(snapshot.DetailsJson);
        var firstName = FirstNonEmpty(snapshot.FirstName, Read(details, "firstName"));
        var lastName = FirstNonEmpty(snapshot.LastName, Read(details, "lastName"));
        var studentName = string.Join(" ", new[] { firstName, lastName }.Where(value => !string.IsNullOrWhiteSpace(value)));
        var university = FirstNonEmpty(snapshot.University, Read(details, "university"));
        var faculty = FirstNonEmpty(snapshot.Faculty, Read(details, "faculty"));
        var program = FirstNonEmpty(snapshot.StudyProgram, Read(details, "studyProgram"), Read(details, "major"));
        var studyYear = FirstNonEmpty(snapshot.StudyYear, Read(details, "studyYear"));
        var graduationYear = FirstNonEmpty(snapshot.GraduationYear, Read(details, "graduationYear"));
        var phone = FirstNonEmpty(snapshot.Phone, Read(details, "phone"));
        var city = FirstNonEmpty(snapshot.City, Read(details, "city"));
        var country = FirstNonEmpty(snapshot.Country, Read(details, "country"));
        var cv = FirstNonEmpty(snapshot.Cv, ReadNested(details, "documents", "cv"));

        var latestApplicationStatus = snapshot.Applications
            .OrderByDescending(application => application.SubmittedAt)
            .Select(application => application.Status)
            .FirstOrDefault();
        var reviewedApplications = snapshot.Applications.Where(application =>
            !string.Equals(application.Status, CandidateStatus.Pending, StringComparison.OrdinalIgnoreCase)).ToList();
        var latestReviewedApplication = reviewedApplications.OrderByDescending(application => application.UpdatedAt).FirstOrDefault();
        var acceptedApplications = snapshot.Applications.Where(application =>
            string.Equals(application.Status, CandidateStatus.Accepted, StringComparison.OrdinalIgnoreCase)).ToList();

        var events = new List<StudentProgressEventDto>
        {
            new("account-created", "Llogaria u krijua", "completed", AsUtc(snapshot.CreatedAt), null),
            new("university-verification", "Verifikimi universitar", VerificationEventStatus(snapshot.VerificationStatus),
                snapshot.VerificationDecidedAt ?? snapshot.VerificationSubmittedAt,
                VerificationDetail(snapshot.VerificationStatus)),
            new("profile-completed", "Profili u plotësua", IsProfileComplete(firstName, lastName, phone, city, country)
                ? "completed" : "pending", null, null),
            new("academic-details", "Të dhënat akademike u plotësuan", IsAcademicProfileComplete(university, faculty, program, studyYear)
                ? "completed" : "pending", null, string.IsNullOrWhiteSpace(graduationYear) ? null : $"Viti i diplomimit: {graduationYear}"),
            new("cv-uploaded", "CV-ja u ngarkua", string.IsNullOrWhiteSpace(cv) ? "pending" : "completed", null, null),
            new("internship-application", "U aplikua për praktikë", snapshot.Applications.Count == 0 ? "pending" : "completed",
                snapshot.Applications.Count == 0 ? null : snapshot.Applications.Min(application => application.SubmittedAt),
                snapshot.Applications.Count == 0 ? null : $"{snapshot.Applications.Count} aplikim(e) gjithsej"),
            new("application-reviewed", "Aplikimi u shqyrtua", reviewedApplications.Any() ? "completed" : "pending",
                latestReviewedApplication?.UpdatedAt,
                latestReviewedApplication is null ? latestApplicationStatus is null ? null : ApplicationStatusDetail(latestApplicationStatus) : ApplicationStatusDetail(latestReviewedApplication.Status)),
            new("internship-accepted", "Praktika u pranua", acceptedApplications.Count == 0 ? "pending" : "completed",
                acceptedApplications.Count == 0 ? null : acceptedApplications.Max(application => application.UpdatedAt), null),
        };

        var hasInternship = snapshot.InternshipStartDate.HasValue;
        var durationWeeks = snapshot.InternshipDurationWeeks.GetValueOrDefault();
        var internshipCompleted = hasInternship && durationWeeks > 0 && CurrentWeek(snapshot.InternshipStartDate!.Value, durationWeeks) >= durationWeeks;
        events.Add(new StudentProgressEventDto("internship-started", "Praktika filloi", hasInternship ? "completed" : "pending",
            snapshot.InternshipStartDate is { } startDate ? AsUtc(startDate) : null,
            hasInternship ? JoinDetail(snapshot.InternshipTitle, snapshot.InternshipCompany) : null));
        events.Add(new StudentProgressEventDto("internship-completed", "Praktika përfundoi", internshipCompleted ? "completed" : "pending",
            internshipCompleted ? AsUtc(snapshot.InternshipStartDate!.Value.AddDays(durationWeeks * 7)) : null, null));

        var currentIndex = events.FindIndex(item => item.Status == "rejected");
        if (currentIndex < 0) currentIndex = events.FindIndex(item => item.Status == "pending");
        if (currentIndex >= 0) events[currentIndex] = events[currentIndex] with { Status = "current" };
        var completedCount = events.Count(item => item.Status == "completed");
        var percentage = (int)Math.Round(completedCount * 100d / events.Count);
        var currentEvent = currentIndex >= 0 ? events[currentIndex] : events.LastOrDefault();
        var currentStatus = currentEvent is null
            ? "Rrugëtimi përfundoi"
            : currentEvent.Status == "completed" ? "Rrugëtimi përfundoi" : CurrentStepDetail(currentEvent);

        return new StudentProgressDto(
            string.IsNullOrWhiteSpace(studentName) ? "Student" : studentName,
            snapshot.IsActive ? "Aktive" : "Joaktive",
            snapshot.Applications.Count,
            percentage,
            currentStatus,
            events);
    }

    private int CurrentWeek(DateOnly startDate, int durationWeeks)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var elapsedDays = Math.Max(0, today.DayNumber - startDate.DayNumber);
        return Math.Min(durationWeeks, elapsedDays / 7 + 1);
    }

    private static bool IsProfileComplete(params string[] values) => values.All(value => !string.IsNullOrWhiteSpace(value));
    private static bool IsAcademicProfileComplete(params string[] values) => values.All(value => !string.IsNullOrWhiteSpace(value));
    private static string VerificationEventStatus(string? status) => status switch
    {
        "verified" => "completed",
        "rejected" => "rejected",
        _ => "pending",
    };

    private static string VerificationDetail(string? status) => status switch
    {
        "verified" => "Studenti është verifikuar nga universiteti",
        "rejected" => "Verifikimi u refuzua",
        "pending" => "Verifikimi është në pritje",
        _ => "Verifikimi nuk është dërguar",
    };

    private static string ApplicationStatusDetail(string status) => status.ToLowerInvariant() switch
    {
        "under review" => "Në shqyrtim",
        "shortlisted" => "Në listën e ngushtë",
        "accepted" => "Pranuar",
        "rejected" => "Refuzuar",
        _ => "Në pritje",
    };

    private static string CurrentStepDetail(StudentProgressEventDto item) => item.Status == "rejected"
        ? $"Kërkohet veprim: {item.Title.ToLowerInvariant()} u refuzua"
        : item.Detail ?? $"Hapi i radhës: {item.Title.ToLowerInvariant()}";

    private static string JoinDetail(string? title, string? company) => string.Join(" · ", new[] { title, company }
        .Where(value => !string.IsNullOrWhiteSpace(value)));

    private static string FirstNonEmpty(params string?[] values) => values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim() ?? string.Empty;

    private static DateTimeOffset AsUtc(DateTime date) => new(DateTime.SpecifyKind(date, DateTimeKind.Utc));
    private static DateTimeOffset AsUtc(DateOnly date) => new(date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

    private static JsonDocument ReadDetails(string? json)
    {
        try { return JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json); }
        catch (JsonException) { return JsonDocument.Parse("{}"); }
    }

    private static string Read(JsonDocument details, string key)
    {
        if (details.RootElement.ValueKind != JsonValueKind.Object || !details.RootElement.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.String)
            return string.Empty;
        return value.GetString() ?? string.Empty;
    }

    private static string ReadNested(JsonDocument details, string parent, string key) =>
        details.RootElement.ValueKind == JsonValueKind.Object && details.RootElement.TryGetProperty(parent, out var nested) &&
        nested.ValueKind == JsonValueKind.Object && nested.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
}
