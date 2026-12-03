using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface ICareerFieldRepository
{
    Task<IReadOnlyList<CareerField>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<CareerField?> FindAsync(string id, CancellationToken cancellationToken);
    Task<IReadOnlyList<BlogStory>> GetLatestStoriesAsync(string fieldName, int limit, CancellationToken cancellationToken);
}
