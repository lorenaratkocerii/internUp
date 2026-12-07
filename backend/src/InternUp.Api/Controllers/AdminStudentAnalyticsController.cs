using InternUp.Domain.Enums;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/student-analytics")]
[Produces("application/json")]
public sealed class AdminStudentAnalyticsController(InternUpDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StudentAnalyticsDto>> Get(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);

        var students = await (from profile in db.StudentProfiles.AsNoTracking()
            join user in db.Users.AsNoTracking() on profile.UserId equals user.Id
            where user.Role == UserRole.Student
            select new { user.Email, profile.University, profile.City }).ToListAsync(cancellationToken);

        var emails = students.Select(student => student.Email).Distinct().ToList();
        var verificationRows = await db.Set<InternUp.Domain.Entities.StudentVerification>().AsNoTracking()
            .Where(item => emails.Contains(item.StudentEmail))
            .OrderByDescending(item => item.SubmittedAt)
            .Select(item => new { item.StudentEmail, item.Status, item.SubmittedAt })
            .ToListAsync(cancellationToken);
        var latestStatus = verificationRows
            .GroupBy(item => item.StudentEmail, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Status, StringComparer.OrdinalIgnoreCase);

        var statuses = students.Select(student => latestStatus.GetValueOrDefault(student.Email, VerificationStatus.Pending)).ToList();
        return Ok(new StudentAnalyticsDto(
            students.Count,
            statuses.Count(status => status == VerificationStatus.Verified),
            statuses.Count(status => status == VerificationStatus.Pending),
            statuses.Count(status => status == VerificationStatus.Rejected),
            GroupByName(students.Select(student => student.University), "I paspecifikuar"),
            GroupByName(students.Select(student => student.City), "I paspecifikuar")));
    }

    private static IReadOnlyList<StudentAnalyticsGroupDto> GroupByName(IEnumerable<string?> values, string fallback) => values
        .Select(value => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim())
        .GroupBy(value => value, StringComparer.OrdinalIgnoreCase)
        .Select(group => new StudentAnalyticsGroupDto(group.Key, group.Count()))
        .OrderByDescending(group => group.Count)
        .ThenBy(group => group.Name, StringComparer.OrdinalIgnoreCase)
        .ToList();

    public sealed record StudentAnalyticsDto(int TotalStudents, int VerifiedStudents, int PendingStudents, int RejectedStudents,
        IReadOnlyList<StudentAnalyticsGroupDto> StudentsByUniversity, IReadOnlyList<StudentAnalyticsGroupDto> StudentsByCity);
    public sealed record StudentAnalyticsGroupDto(string Name, int Count);
}
