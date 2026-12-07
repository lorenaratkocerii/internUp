using InternUp.Application.Ports.Outbound;
using InternUp.Application.Students;
using InternUp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfStudentProfileCompletionRepository(InternUpDbContext context) : IStudentProfileCompletionRepository
{
    public async Task<StudentProfileCompletionSnapshot?> GetSnapshotAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == userId && item.Role == UserRole.Student, cancellationToken);
        if (user is null) return null;

        var profile = await context.StudentProfiles.AsNoTracking()
            .SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        if (profile is null) return null;

        return new StudentProfileCompletionSnapshot(
            profile.FirstName,
            profile.LastName,
            user.Email,
            profile.Phone,
            profile.City,
            profile.Country,
            profile.University,
            profile.Faculty,
            profile.StudyProgram,
            profile.StudyYear,
            profile.GraduationYear,
            profile.Gpa,
            profile.Cv,
            profile.Transcript,
            profile.Github,
            profile.Portfolio,
            profile.DetailsJson);
    }
}
