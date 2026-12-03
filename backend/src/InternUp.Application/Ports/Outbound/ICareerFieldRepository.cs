using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface ICareerFieldRepository
{
    Task<IReadOnlyList<CareerField>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<CareerField?> FindAsync(string id, CancellationToken cancellationToken);
    Task<CareerField?> FindForUpdateAsync(string id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken);
    Task<bool> NameExistsAsync(string name, string? exceptId, CancellationToken cancellationToken);
    Task<int> GetNextDisplayOrderAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BlogStory>> GetLatestStoriesAsync(string fieldName, int limit, CancellationToken cancellationToken);
    Task<IReadOnlyList<BlogStory>> GetStoriesForUpdateAsync(string fieldName, CancellationToken cancellationToken);
    void Add(CareerField field);
}
