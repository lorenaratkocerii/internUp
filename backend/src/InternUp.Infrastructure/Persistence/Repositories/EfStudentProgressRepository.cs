using InternUp.Application.Ports.Outbound;
using InternUp.Application.Students;
using InternUp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfStudentProgressRepository(InternUpDbContext context) : IStudentProgressRepository
{
    public async Task<StudentProgressSnapshot?> GetSnapshotAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == userId && item.Role == UserRole.Student, cancellationToken);
        if (user is null) return null;

        var profile = await context.StudentProfiles.AsNoTracking()
            .SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        var verification = await context.Set<InternUp.Domain.Entities.StudentVerification>().AsNoTracking()
            .Where(item => item.StudentEmail == user.Email)
            .OrderByDescending(item => item.SubmittedAt)
            .ThenBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        var applications = await context.StudentApplications.AsNoTracking()
            .Where(item => item.StudentUserId == userId)
            .Select(item => new StudentApplicationProgressSnapshot(item.Status, item.SubmittedAt, item.UpdatedAt))
            .ToListAsync(cancellationToken);
        var internshipProgress = await context.StudentInternshipProgress.AsNoTracking()
            .SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);

        return new StudentProgressSnapshot(
            user.Email,
            user.CreatedAt,
            user.IsActive,
            profile?.FirstName ?? string.Empty,
            profile?.LastName ?? string.Empty,
            profile?.Phone ?? string.Empty,
            profile?.City ?? string.Empty,
            profile?.Country ?? string.Empty,
            profile?.University ?? string.Empty,
            profile?.Faculty ?? string.Empty,
            profile?.StudyProgram ?? string.Empty,
            profile?.StudyYear ?? string.Empty,
            profile?.GraduationYear ?? string.Empty,
            profile?.Gpa ?? string.Empty,
            profile?.Cv ?? string.Empty,
            profile?.Transcript ?? string.Empty,
            profile?.DetailsJson ?? "{}",
            verification?.Status.ToDisplay(),
            verification?.SubmittedAt,
            verification?.DecidedAt,
            applications,
            internshipProgress?.StartDate,
            internshipProgress?.DurationWeeks,
            internshipProgress?.InternshipTitle,
            internshipProgress?.CompanyName);
    }
}
