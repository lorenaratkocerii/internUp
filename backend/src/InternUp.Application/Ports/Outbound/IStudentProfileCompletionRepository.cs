using InternUp.Application.Students;

namespace InternUp.Application.Ports.Outbound;

public interface IStudentProfileCompletionRepository
{
    Task<StudentProfileCompletionSnapshot?> GetSnapshotAsync(Guid userId, CancellationToken cancellationToken);
}
