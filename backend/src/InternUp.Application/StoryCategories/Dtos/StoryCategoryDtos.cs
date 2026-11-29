namespace InternUp.Application.StoryCategories.Dtos;

public sealed record StoryCategoryDto(string Id, string Title, string Description, string Icon,
    int DisplayOrder, bool IsActive, DateTimeOffset CreatedAt);

public sealed record SaveStoryCategoryRequest(string? Id, string Title, string Description, string Icon,
    int? DisplayOrder, bool IsActive = true);
