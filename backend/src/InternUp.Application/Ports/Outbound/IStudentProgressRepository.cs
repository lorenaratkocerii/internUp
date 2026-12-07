using InternUp.Application.Students;

namespace InternUp.Application.Ports.Outbound;

public interface IStudentProgressRepository
{
    Task<StudentProgressSnapshot?> GetSnapshotAsync(Guid userId, CancellationToken cancellationToken);
}
