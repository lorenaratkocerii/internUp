using System.Security.Claims;
using System.Text.Json;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/student")]
[Produces("application/json")]
public sealed class StudentDashboardController(InternUpDbContext db, TimeProvider timeProvider) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetDashboard(CancellationToken cancellationToken)
    {
        if (!TryGetStudentId(out var userId)) return StatusCode(StatusCodes.Status403Forbidden);
        var profile = await db.StudentProfiles.AsNoTracking().SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (profile is null) return NotFound();

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var applications = await LoadApplicationsAsync(userId, profile, User.FindFirstValue(ClaimTypes.Email) ?? "", cancellationToken);
        var recommendations = await db.Internships.AsNoTracking()
            .Include(item => item.Company)
            .Include(item => item.Skills.OrderBy(skill => skill.Id))
            .Where(item => item.OpensAt <= today && item.ClosesAt >= today && item.Seats > 0)
            .OrderByDescending(item => item.Featured)
            .ThenBy(item => item.DisplayOrder)
            .Take(3)
            .ToListAsync(cancellationToken);
        var progress = await db.StudentInternshipProgress.AsNoTracking().SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        var details = ReadDetails(profile.DetailsJson);
        var name = Read(details, "firstName", profile.FirstName);
        var lastName = Read(details, "lastName", profile.LastName);

        return Ok(new StudentDashboardDto(
            string.Join(" ", new[] { name, lastName }.Where(value => !string.IsNullOrWhiteSpace(value))),
            applications,
            recommendations.Select(item => ToRecommendation(item, today)).ToList(),
            progress is null ? null : ToProgress(progress, today)));
    }

    [HttpGet("applications")]
    public async Task<ActionResult<IReadOnlyList<StudentApplicationDto>>> GetApplications(CancellationToken cancellationToken)
    {
        if (!TryGetStudentId(out var userId)) return StatusCode(StatusCodes.Status403Forbidden);
        var profile = await db.StudentProfiles.AsNoTracking().SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (profile is null) return NotFound();
        return Ok(await LoadApplicationsAsync(userId, profile, User.FindFirstValue(ClaimTypes.Email) ?? "", cancellationToken));
    }

    [HttpPost("applications")]
    public async Task<ActionResult<StudentApplicationDto>> Apply(ApplyToInternshipRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetStudentId(out var userId)) return StatusCode(StatusCodes.Status403Forbidden);
        if (string.IsNullOrWhiteSpace(request.InternshipId) || request.InternshipId.Length > 100 ||
            (request.Cv?.Length ?? 0) > 500 || (request.CoverLetter?.Length ?? 0) > 500 || (request.Message?.Length ?? 0) > 2000)
            return BadRequest(new { title = "Të dhënat e aplikimit nuk janë të vlefshme." });

        var profile = await db.StudentProfiles.SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (profile is null) return NotFound();

        var email = (User.FindFirstValue(ClaimTypes.Email) ?? "").Trim().ToLowerInvariant();
        var latestVerification = await db.Set<StudentVerification>().AsNoTracking()
            .Where(item => item.StudentEmail == email)
            .OrderByDescending(item => item.SubmittedAt)
            .ThenBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (latestVerification?.Status != VerificationStatus.Verified)
            return StatusCode(StatusCodes.Status403Forbidden, new { title = "Duhet të verifikohesh si student para se të aplikosh." });

        var internship = await db.Internships.AsNoTracking()
            .Include(item => item.Company)
            .Include(item => item.Skills)
            .SingleOrDefaultAsync(item => item.Id == request.InternshipId.Trim(), cancellationToken);
        if (internship is null) return NotFound(new { title = "Kjo pozitë nuk ekziston në databazë." });
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        if (internship.GetStatus(today) == ApplicationStatus.Closed)
            return Conflict(new { title = "Afati i aplikimit për këtë pozitë ka përfunduar." });

        var cv = string.IsNullOrWhiteSpace(request.Cv) ? profile.Cv : request.Cv.Trim();
        if (string.IsNullOrWhiteSpace(cv))
        {
            var details = ReadDetails(profile.DetailsJson);
            cv = Read(Read(details, "documents", new Dictionary<string, string>()), "cv", "");
        }
        if (string.IsNullOrWhiteSpace(cv) || !cv.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { title = "Zgjidh një CV në formatin PDF për të aplikuar." });

        var now = timeProvider.GetUtcNow();
        var existingApplication = await db.StudentApplications.SingleOrDefaultAsync(item =>
            item.StudentUserId == userId && item.InternshipId == internship.Id, cancellationToken);
        if (existingApplication is not null)
        {
            if (existingApplication.Status != "Rejected") return Conflict(new { title = "Ke aplikuar tashmë për këtë pozitë." });
            existingApplication.Cv = cv;
            existingApplication.CoverLetter = request.CoverLetter?.Trim() ?? "";
            existingApplication.Message = request.Message?.Trim() ?? "";
            existingApplication.Status = "Pending";
            existingApplication.SubmittedAt = now;
            existingApplication.UpdatedAt = now;
            try { await db.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException) { return Conflict(new { title = "Ke aplikuar tashmë për këtë pozitë." }); }
            return Ok(ToApplicationDto(existingApplication, internship, profile, email));
        }

        var application = new StudentApplication
        {
            Id = $"app-{Guid.NewGuid():N}",
            StudentUserId = userId,
            InternshipId = internship.Id,
            Cv = cv,
            CoverLetter = request.CoverLetter?.Trim() ?? "",
            Message = request.Message?.Trim() ?? "",
            Status = "Pending",
            SubmittedAt = now,
            UpdatedAt = now,
        };
        db.StudentApplications.Add(application);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict(new { title = "Ke aplikuar tashmë për këtë pozitë." }); }
        return StatusCode(StatusCodes.Status201Created, ToApplicationDto(application, internship, profile, email));
    }

    private bool TryGetStudentId(out Guid userId)
    {
        userId = Guid.Empty;
        return User.IsInRole("student") && Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
    }

    private async Task<List<StudentApplicationDto>> LoadApplicationsAsync(Guid userId, StudentProfile profile, string email, CancellationToken cancellationToken)
    {
        var records = await db.StudentApplications.AsNoTracking()
            .Where(item => item.StudentUserId == userId)
            .OrderByDescending(item => item.SubmittedAt)
            .ToListAsync(cancellationToken);
        var internshipIds = records.Select(item => item.InternshipId).Distinct().ToList();
        var internships = await db.Internships.AsNoTracking().Include(item => item.Company).Where(item => internshipIds.Contains(item.Id)).ToDictionaryAsync(item => item.Id, cancellationToken);
        var details = ReadDetails(profile.DetailsJson);
        var skills = Read(details, "technicalSkills", new List<string>());
        var student = new ApplicationStudentDto(
            email,
            string.Join(" ", new[] { Read(details, "firstName", profile.FirstName), Read(details, "lastName", profile.LastName) }.Where(value => !string.IsNullOrWhiteSpace(value))),
            profile.University,
            profile.StudyProgram,
            profile.City,
            skills);
        return records.Where(item => internships.ContainsKey(item.InternshipId))
            .Select(item => ToApplicationDto(item, internships[item.InternshipId], profile, email, student))
            .ToList();
    }

    private static StudentApplicationDto ToApplicationDto(StudentApplication application, Internship internship, StudentProfile profile, string email, ApplicationStudentDto? student = null)
    {
        var details = ReadDetails(profile.DetailsJson);
        student ??= new ApplicationStudentDto(
            email,
            string.Join(" ", new[] { Read(details, "firstName", profile.FirstName), Read(details, "lastName", profile.LastName) }.Where(value => !string.IsNullOrWhiteSpace(value))),
            profile.University,
            profile.StudyProgram,
            profile.City,
            Read(details, "technicalSkills", new List<string>()));
        return new StudentApplicationDto(
            application.Id, application.InternshipId, internship.CompanyId, internship.Title, internship.Company.Name,
            student, application.Cv, application.CoverLetter, application.Message, application.Status, application.SubmittedAt, application.UpdatedAt);
    }

    private static StudentRecommendationDto ToRecommendation(Internship internship, DateOnly today) => new(
        internship.Id, internship.Title, internship.CompanyId, internship.Company.Name, internship.Location,
        internship.WorkMode.ToDisplay(), internship.DurationMonths, internship.Paid, internship.Stipend,
        internship.Skills.Select(skill => skill.Name).ToList(), internship.ClosesAt,
        internship.GetStatus(today) != ApplicationStatus.Closed);

    private static StudentProgressDto ToProgress(StudentInternshipProgress progress, DateOnly today)
    {
        var elapsedDays = Math.Max(0, today.DayNumber - progress.StartDate.DayNumber);
        var currentWeek = Math.Min(progress.DurationWeeks, elapsedDays / 7 + 1);
        return new StudentProgressDto(
            progress.InternshipTitle, progress.CompanyName, progress.StartDate, progress.DurationWeeks, currentWeek,
            (int)Math.Round(currentWeek * 100d / progress.DurationWeeks), progress.UpdatedAt);
    }

    private static JsonDocument ReadDetails(string? json)
    {
        try { return JsonDocument.Parse(json ?? "{}"); }
        catch (JsonException) { return JsonDocument.Parse("{}"); }
    }

    private static T Read<T>(JsonDocument details, string key, T fallback) =>
        details.RootElement.ValueKind == JsonValueKind.Object && details.RootElement.TryGetProperty(key, out var value)
            ? ReadValue(value, fallback)
            : fallback;

    private static T Read<T>(Dictionary<string, string> details, string key, T fallback) =>
        details.TryGetValue(key, out var value) && typeof(T) == typeof(string) ? (T)(object)value : fallback;

    private static T ReadValue<T>(JsonElement value, T fallback)
    {
        try { return value.ValueKind == JsonValueKind.Null ? fallback : value.Deserialize<T>(new JsonSerializerOptions(JsonSerializerDefaults.Web))!; }
        catch (JsonException) { return fallback; }
    }

    public sealed record StudentDashboardDto(string StudentName, IReadOnlyList<StudentApplicationDto> Applications,
        IReadOnlyList<StudentRecommendationDto> Recommendations, StudentProgressDto? Progress);
    public sealed record ApplicationStudentDto(string Email, string Name, string University, string Major, string City, IReadOnlyList<string> Skills);
    public sealed record StudentApplicationDto(string Id, string InternshipId, string CompanyId, string PositionTitle, string CompanyName,
        ApplicationStudentDto Student, string Cv, string CoverLetter, string Message, string Status, DateTimeOffset SubmittedAt, DateTimeOffset UpdatedAt);
    public sealed record StudentRecommendationDto(string Id, string Title, string CompanyId, string Company, string Location,
        string WorkMode, int DurationMonths, bool Paid, decimal? Stipend, IReadOnlyList<string> Skills, DateOnly ClosesAt, bool CanApply);
    public sealed record StudentProgressDto(string InternshipTitle, string CompanyName, DateOnly StartDate, int DurationWeeks,
        int CurrentWeek, int Percentage, DateTimeOffset UpdatedAt);
    public sealed record ApplyToInternshipRequest(string InternshipId, string Cv, string? CoverLetter, string? Message);
}
