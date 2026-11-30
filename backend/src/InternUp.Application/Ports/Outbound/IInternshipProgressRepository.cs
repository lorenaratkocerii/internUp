using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface IInternshipProgressRepository
{
    Task<StudentInternshipProgress?> FindAsync(Guid userId, CancellationToken cancellationToken);
    void Add(StudentInternshipProgress progress);
}
