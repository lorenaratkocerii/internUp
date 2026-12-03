using InternUp.Application.CareerFields.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface ICareerFieldUseCases
{
    Task<IReadOnlyList<CareerFieldSummaryDto>> ListAsync(CancellationToken cancellationToken);
    Task<CareerFieldDetailDto> GetAsync(string id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AdminCareerFieldDto>> GetAllForAdminAsync(CancellationToken cancellationToken);
    Task<AdminCareerFieldDto> CreateAsync(SaveCareerFieldRequest request, CancellationToken cancellationToken);
    Task<AdminCareerFieldDto> UpdateAsync(string id, SaveCareerFieldRequest request, CancellationToken cancellationToken);
    Task<AdminCareerFieldDto> DeactivateAsync(string id, CancellationToken cancellationToken);
}
