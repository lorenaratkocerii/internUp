using InternUp.Application.Students;

namespace InternUp.Application.Ports.Inbound;

public interface IStudentProfileCompletionUseCases
{
    Task<StudentProfileCompletionDto?> GetCompletionAsync(Guid userId, CancellationToken cancellationToken);
}
