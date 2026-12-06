using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface IFaqRepository
{
    Task<IReadOnlyList<FaqItem>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<FaqItem?> FindForUpdateAsync(string id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken);
    Task<bool> QuestionExistsAsync(string question, string? exceptId, CancellationToken cancellationToken);
    Task<int> GetNextDisplayOrderAsync(CancellationToken cancellationToken);
    void Add(FaqItem item);
}
