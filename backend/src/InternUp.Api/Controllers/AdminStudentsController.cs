using System.Security.Claims;
using System.Text.Json;
using InternUp.Domain.Enums;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/students")]
[Produces("application/json")]
public sealed class AdminStudentsController(InternUpDbContext db) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var records = await (from profile in db.StudentProfiles.AsNoTracking()
            join user in db.Users.AsNoTracking() on profile.UserId equals user.Id
            orderby user.CreatedAt descending
            select new { Profile = profile, User = user }).ToListAsync(cancellationToken);
        var emails = records.Select(record => record.User.Email).ToList();
        var verifications = await db.Set<InternUp.Domain.Entities.StudentVerification>().AsNoTracking()
            .Where(item => emails.Contains(item.StudentEmail)).OrderByDescending(item => item.SubmittedAt).ToListAsync(cancellationToken);
        var latest = verifications.GroupBy(item => item.StudentEmail, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Status.ToDisplay(), StringComparer.OrdinalIgnoreCase);
        var ids = records.Select(record => record.User.Id).ToList();
        var applications = await (from application in db.StudentApplications.AsNoTracking()
            join internship in db.Internships.AsNoTracking() on application.InternshipId equals internship.Id
            where ids.Contains(application.StudentUserId)
            select new { application.StudentUserId, application.Id, application.Status, application.SubmittedAt, Internship = internship.Title })
            .ToListAsync(cancellationToken);
        var appsByStudent = applications.GroupBy(item => item.StudentUserId).ToDictionary(group => group.Key, group => group
            .OrderByDescending(item => item.SubmittedAt).Select(item => new StudentApplicationDto(item.Id, item.Internship, item.Status, item.SubmittedAt)).ToList());
        return Ok(records.Select(record => ToDto(record.Profile, record.User, latest.GetValueOrDefault(record.User.Email, "pending"), appsByStudent.GetValueOrDefault(record.User.Id, []))).ToList());
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult<StudentDto>> SetStatus(Guid id, AccountStatusRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var user = await db.Users.SingleOrDefaultAsync(item => item.Id == id && item.Role == UserRole.Student, cancellationToken);
        var profile = await db.StudentProfiles.SingleOrDefaultAsync(item => item.UserId == id, cancellationToken);
        if (user is null || profile is null) return NotFound();
        user.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        var status = await LatestVerification(user.Email, cancellationToken);
        return Ok(ToDto(profile, user, status, []));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var user = await db.Users.SingleOrDefaultAsync(item => item.Id == id && item.Role == UserRole.Student, cancellationToken);
        if (user is null) return NotFound();
        db.Users.Remove(user);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<string> LatestVerification(string email, CancellationToken cancellationToken) =>
        (await db.Set<InternUp.Domain.Entities.StudentVerification>().AsNoTracking().Where(item => item.StudentEmail == email)
            .OrderByDescending(item => item.SubmittedAt).Select(item => (VerificationStatus?)item.Status).FirstOrDefaultAsync(cancellationToken))?.ToDisplay() ?? "pending";

    private static StudentDto ToDto(InternUp.Domain.Entities.StudentProfile profile, InternUp.Domain.Entities.User user, string verification, List<StudentApplicationDto> applications)
    {
        JsonDocument details;
        try { details = JsonDocument.Parse(profile.DetailsJson); } catch (JsonException) { details = JsonDocument.Parse("{}"); }
        using (details)
        {
            var root = details.RootElement;
            string Read(string name, string fallback = "") => root.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.String ? item.GetString() ?? fallback : fallback;
            string ReadNested(string parent, string name, string fallback = "") => root.TryGetProperty(parent, out var p) && p.ValueKind == JsonValueKind.Object && p.TryGetProperty(name, out var item) && item.ValueKind == JsonValueKind.String ? item.GetString() ?? fallback : fallback;
            List<string> List(string name) { try { return root.TryGetProperty(name, out var item) ? item.Deserialize<List<string>>(JsonOptions) ?? [] : []; } catch (JsonException) { return []; } }
            return new StudentDto(user.Id, user.Email, $"{profile.FirstName} {profile.LastName}".Trim(), profile.FirstName, profile.LastName,
                Read("photo"), profile.Phone, profile.City, profile.Country, profile.University, profile.Faculty, profile.StudyProgram,
                List("technicalSkills").Concat(List("softSkills")).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
                ReadNested("documents", "cv", profile.Cv), verification, user.CreatedAt, user.IsActive, applications);
        }
    }

    public sealed record AccountStatusRequest(bool IsActive);
    public sealed record StudentApplicationDto(string Id, string PositionTitle, string Status, DateTimeOffset SubmittedAt);
    public sealed record StudentDto(Guid Id, string Email, string Name, string FirstName, string LastName, string Photo, string Phone,
        string City, string Country, string University, string Faculty, string Major, IReadOnlyList<string> Skills, string Cv,
        string VerificationStatus, DateTime CreatedAt, bool IsActive, IReadOnlyList<StudentApplicationDto> Applications);
}
