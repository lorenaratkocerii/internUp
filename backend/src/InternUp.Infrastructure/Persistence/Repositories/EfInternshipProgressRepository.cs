using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfInternshipProgressRepository(InternUpDbContext context) : IInternshipProgressRepository
{
    public Task<StudentInternshipProgress?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        context.StudentInternshipProgress.FirstOrDefaultAsync(progress => progress.UserId == userId, cancellationToken);

    public void Add(StudentInternshipProgress progress) => context.StudentInternshipProgress.Add(progress);
}
