using InternUp.Application.CareerFields.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface ICareerFieldUseCases
{
    Task<IReadOnlyList<CareerFieldSummaryDto>> ListAsync(CancellationToken cancellationToken);
    Task<CareerFieldDetailDto> GetAsync(string id, CancellationToken cancellationToken);
}
