using InternUp.Application.Faq.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface IFaqUseCases
{
    Task<IReadOnlyList<FaqItemDto>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<AdminFaqItemDto>> GetAllForAdminAsync(CancellationToken cancellationToken);
    Task<AdminFaqItemDto> CreateAsync(SaveFaqItemRequest request, CancellationToken cancellationToken);
    Task<AdminFaqItemDto> UpdateAsync(string id, SaveFaqItemRequest request, CancellationToken cancellationToken);
    Task<AdminFaqItemDto> DeactivateAsync(string id, CancellationToken cancellationToken);
}
