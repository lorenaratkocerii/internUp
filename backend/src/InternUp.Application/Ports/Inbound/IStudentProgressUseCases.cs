using InternUp.Application.Students;

namespace InternUp.Application.Ports.Inbound;

public interface IStudentProgressUseCases
{
    Task<StudentProgressDto?> GetProgressAsync(Guid userId, CancellationToken cancellationToken);
}
