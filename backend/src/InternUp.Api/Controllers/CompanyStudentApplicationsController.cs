using System.Security.Claims;
using System.Text.Json;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/company/applications")]
[Produces("application/json")]
public sealed class CompanyStudentApplicationsController(InternUpDbContext db, TimeProvider timeProvider) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CompanyApplicationDto>>> List(CancellationToken cancellationToken)
    {
        var companyProfile = await GetCompanyProfileAsync(cancellationToken);
        if (companyProfile is null) return StatusCode(StatusCodes.Status403Forbidden);

        var applications = await db.StudentApplications.AsNoTracking()
            .Join(db.Internships.AsNoTracking().Include(item => item.Company), application => application.InternshipId,
                internship => internship.Id, (application, internship) => new { application, internship })
            .Where(item => item.internship.Company.Name == companyProfile.CompanyName)
            .OrderByDescending(item => item.application.SubmittedAt)
            .ToListAsync(cancellationToken);

        var result = new List<CompanyApplicationDto>(applications.Count);
        foreach (var item in applications)
        {
            var student = await db.StudentProfiles.AsNoTracking().SingleOrDefaultAsync(profile => profile.UserId == item.application.StudentUserId, cancellationToken);
            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(account => account.Id == item.application.StudentUserId, cancellationToken);
            if (student is null || user is null) continue;
            var details = ReadDetails(student.DetailsJson);
            var skills = Read(details, "technicalSkills", new List<string>());
            var email = user.Email;
            var verified = await db.Set<StudentVerification>().AsNoTracking()
                .Where(verification => verification.StudentEmail == email)
                .OrderByDescending(verification => verification.SubmittedAt)
                .Select(verification => verification.Status == VerificationStatus.Verified)
                .FirstOrDefaultAsync(cancellationToken);
            result.Add(new CompanyApplicationDto(
                item.application.Id, item.application.InternshipId, item.internship.CompanyId, item.internship.Title,
                item.internship.Company.Name,
                new ApplicationStudentDto(email,
                    string.Join(" ", new[] { Read(details, "firstName", student.FirstName), Read(details, "lastName", student.LastName) }
                        .Where(value => !string.IsNullOrWhiteSpace(value))),
                    student.University, student.StudyProgram, student.City, skills),
                item.application.Cv, item.application.CoverLetter, item.application.Message, item.application.Status,
                item.application.SubmittedAt, item.application.UpdatedAt, verified ? item.internship.Company.Name : null));
        }
        return Ok(result);
    }

    [HttpPut("{id}/decision")]
    public async Task<ActionResult<CompanyApplicationDto>> Decide(string id, DecideCompanyApplicationRequest request, CancellationToken cancellationToken)
    {
        var companyProfile = await GetCompanyProfileAsync(cancellationToken);
        if (companyProfile is null) return StatusCode(StatusCodes.Status403Forbidden);

        var application = await db.StudentApplications.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (application is null) return NotFound();
        var internship = await db.Internships.AsNoTracking().Include(item => item.Company)
            .SingleOrDefaultAsync(item => item.Id == application.InternshipId, cancellationToken);
        if (internship is null || !string.Equals(internship.Company.Name, companyProfile.CompanyName, StringComparison.OrdinalIgnoreCase))
            return StatusCode(StatusCodes.Status403Forbidden);

        var allowed = application.Status switch
        {
            "Pending" => request.Status is "Under Review" or "Shortlisted" or "Accepted" or "Rejected",
            "Under Review" => request.Status is "Shortlisted" or "Accepted" or "Rejected",
            "Shortlisted" => request.Status is "Under Review" or "Accepted" or "Rejected",
            "Rejected" => request.Status == "Under Review",
            _ => false,
        };
        if (!allowed) return Conflict(new { title = "Ky ndryshim i statusit nuk lejohet." });

        if (request.Status == "Accepted")
        {
            var accepted = await db.StudentApplications.CountAsync(item => item.InternshipId == internship.Id && item.Status == "Accepted", cancellationToken);
            if (accepted >= internship.Seats) return Conflict(new { title = "Nuk ka vende të lira për këtë praktikë." });
        }

        application.Status = request.Status;
        application.UpdatedAt = timeProvider.GetUtcNow();
        if (request.Status == "Accepted")
        {
            var progress = await db.StudentInternshipProgress.SingleOrDefaultAsync(item => item.UserId == application.StudentUserId, cancellationToken);
            if (progress is null)
            {
                progress = new StudentInternshipProgress { UserId = application.StudentUserId };
                db.StudentInternshipProgress.Add(progress);
            }
            progress.InternshipTitle = internship.Title;
            progress.CompanyName = internship.Company.Name;
            progress.StartDate = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
            progress.DurationWeeks = Math.Max(1, internship.DurationMonths * 4);
            progress.CurrentWeek = 1;
            progress.UpdatedAt = application.UpdatedAt;
        }

        await db.SaveChangesAsync(cancellationToken);
        var student = await db.StudentProfiles.AsNoTracking().SingleAsync(item => item.UserId == application.StudentUserId, cancellationToken);
        var user = await db.Users.AsNoTracking().SingleAsync(item => item.Id == application.StudentUserId, cancellationToken);
        var details = ReadDetails(student.DetailsJson);
        var dto = new CompanyApplicationDto(
            application.Id, application.InternshipId, internship.CompanyId, internship.Title, internship.Company.Name,
            new ApplicationStudentDto(user.Email,
                string.Join(" ", new[] { Read(details, "firstName", student.FirstName), Read(details, "lastName", student.LastName) }
                    .Where(value => !string.IsNullOrWhiteSpace(value))), student.University, student.StudyProgram, student.City,
                Read(details, "technicalSkills", new List<string>())), application.Cv, application.CoverLetter,
            application.Message, application.Status, application.SubmittedAt, application.UpdatedAt, internship.Company.Name);
        return Ok(dto);
    }

    private Task<CompanyProfile?> GetCompanyProfileAsync(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("kompani") || !Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Task.FromResult<CompanyProfile?>(null);
        return db.CompanyProfiles.AsNoTracking().SingleOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);
    }

    private static JsonDocument ReadDetails(string? json)
    {
        try { return JsonDocument.Parse(json ?? "{}"); }
        catch (JsonException) { return JsonDocument.Parse("{}"); }
    }

    private static T Read<T>(JsonDocument details, string key, T fallback)
    {
        if (details.RootElement.ValueKind != JsonValueKind.Object || !details.RootElement.TryGetProperty(key, out var value)) return fallback;
        try { return value.ValueKind == JsonValueKind.Null ? fallback : value.Deserialize<T>(new JsonSerializerOptions(JsonSerializerDefaults.Web))!; }
        catch (JsonException) { return fallback; }
    }

    public sealed record DecideCompanyApplicationRequest(string Status);
    public sealed record ApplicationStudentDto(string Email, string Name, string University, string Major, string City, IReadOnlyList<string> Skills);
    public sealed record CompanyApplicationDto(string Id, string InternshipId, string CompanyId, string PositionTitle, string CompanyName,
        ApplicationStudentDto Student, string Cv, string CoverLetter, string Message, string Status, DateTimeOffset SubmittedAt,
        DateTimeOffset UpdatedAt, string? VerifiedBy, bool PositionExists = true);
}
