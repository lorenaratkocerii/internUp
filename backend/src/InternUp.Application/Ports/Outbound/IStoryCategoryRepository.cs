using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface IStoryCategoryRepository
{
    Task<IReadOnlyList<StoryCategory>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<StoryCategory?> FindAsync(string id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken);
    Task<int> GetNextDisplayOrderAsync(CancellationToken cancellationToken);
    void Add(StoryCategory category);
}
