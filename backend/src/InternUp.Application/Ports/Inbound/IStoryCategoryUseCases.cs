using InternUp.Application.StoryCategories.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface IStoryCategoryUseCases
{
    Task<IReadOnlyList<StoryCategoryDto>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken);
    Task<StoryCategoryDto> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<StoryCategoryDto> CreateAsync(SaveStoryCategoryRequest request, CancellationToken cancellationToken);
    Task<StoryCategoryDto> UpdateAsync(string id, SaveStoryCategoryRequest request, CancellationToken cancellationToken);
    Task<StoryCategoryDto> DeactivateAsync(string id, CancellationToken cancellationToken);
}
