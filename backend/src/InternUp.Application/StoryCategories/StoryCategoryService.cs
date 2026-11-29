using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Application.StoryCategories.Dtos;
using InternUp.Domain.Entities;
using InternUp.Domain.Exceptions;

namespace InternUp.Application.StoryCategories;

public sealed class StoryCategoryService(IStoryCategoryRepository categories, IUnitOfWork unitOfWork)
    : IStoryCategoryUseCases
{
    public async Task<IReadOnlyList<StoryCategoryDto>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken) =>
        (await categories.GetAllAsync(activeOnly, cancellationToken)).Select(ToDto).ToList();

    public async Task<StoryCategoryDto> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var category = await categories.FindAsync(id, cancellationToken) ?? throw new NotFoundException($"Kategoria '{id}' nuk u gjet.");
        return ToDto(category);
    }

    public async Task<StoryCategoryDto> CreateAsync(SaveStoryCategoryRequest request, CancellationToken cancellationToken)
    {
        var id = RequireId(request.Id);
        if (await categories.ExistsAsync(id, cancellationToken)) throw new ConflictException($"Kategoria '{id}' ekziston tashmë.");
        if (request.DisplayOrder < 0) throw new DomainException("Renditja nuk mund të jetë negative.");
        var category = new StoryCategory
        {
            Id = id,
            Title = Required(request.Title, 120, nameof(request.Title)),
            Description = Required(request.Description, 500, nameof(request.Description)),
            Icon = Required(request.Icon, 80, nameof(request.Icon)),
            DisplayOrder = request.DisplayOrder ?? await categories.GetNextDisplayOrderAsync(cancellationToken),
            IsActive = request.IsActive,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        categories.Add(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(category);
    }

    public async Task<StoryCategoryDto> UpdateAsync(string id, SaveStoryCategoryRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Id) && !string.Equals(request.Id.Trim(), id, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("ID nË trup nuk përputhet me ID-në në adresë.");
        var category = await categories.FindAsync(id, cancellationToken) ?? throw new NotFoundException($"Kategoria '{id}' nuk u gjet.");
        if (request.DisplayOrder < 0) throw new DomainException("Renditja nuk mund të jetë negative.");
        category.Title = Required(request.Title, 120, nameof(request.Title));
        category.Description = Required(request.Description, 500, nameof(request.Description));
        category.Icon = Required(request.Icon, 80, nameof(request.Icon));
        category.DisplayOrder = request.DisplayOrder ?? category.DisplayOrder;
        category.IsActive = request.IsActive;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(category);
    }

    public async Task<StoryCategoryDto> DeactivateAsync(string id, CancellationToken cancellationToken)
    {
        var category = await categories.FindAsync(id, cancellationToken) ?? throw new NotFoundException($"Kategoria '{id}' nuk u gjet.");
        category.IsActive = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(category);
    }

    private static string RequireId(string? value)
    {
        var id = value?.Trim().ToLowerInvariant() ?? "";
        if (id.Length is < 2 or > 100 || id.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '-'))
            throw new DomainException("ID-ja duhet të ketë 2-100 shkronja, numra ose viza.");
        return id;
    }

    private static string Required(string? value, int maxLength, string field)
    {
        var normalized = value?.Trim() ?? "";
        if (normalized.Length == 0 || normalized.Length > maxLength) throw new DomainException($"Fusha {field} duhet të ketë 1-{maxLength} karaktere.");
        return normalized;
    }

    private static StoryCategoryDto ToDto(StoryCategory category) => new(category.Id, category.Title, category.Description,
        category.Icon, category.DisplayOrder, category.IsActive, category.CreatedAt);
}
