using InternUp.Application.Universities.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface IUniversityUseCases
{
    Task<UniversityListDto> SearchAsync(
        string? query,
        string? type,
        string? city,
        int? page,
        int? pageSize,
        CancellationToken cancellationToken);
    Task<UniversityDto> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<UniversityDto> CreateAsync(SaveUniversityRequest request, CancellationToken cancellationToken);
    Task<UniversityDto> CreateForRepresentativeAsync(SaveUniversityRequest request, CancellationToken cancellationToken);
    Task<UniversityDto> UpdateAsync(string id, SaveUniversityRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(string id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AdminUniversityDto>> GetAllForAdminAsync(CancellationToken cancellationToken);
    Task<AdminUniversityDto> CreateForAdminAsync(SaveAdminUniversityRequest request, CancellationToken cancellationToken);
    Task<AdminUniversityDto> UpdateForAdminAsync(string id, SaveAdminUniversityRequest request, CancellationToken cancellationToken);
    Task DeleteForAdminAsync(string id, CancellationToken cancellationToken);
    Task<bool> CanRepresentativeManageAsync(string? universityId, Guid userId, string email, CancellationToken cancellationToken);
    Task<string?> FindRepresentedUniversityIdAsync(Guid userId, string email, CancellationToken cancellationToken);
    Task<IReadOnlyList<UniversityStudentApplicationDto>> GetStudentApplicationsAsync(Guid userId, string email, CancellationToken cancellationToken);
}
