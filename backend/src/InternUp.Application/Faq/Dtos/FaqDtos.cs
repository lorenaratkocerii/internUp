namespace InternUp.Application.Faq.Dtos;

public sealed record FaqItemDto(string Id, string Question, string Answer);

public sealed record AdminFaqItemDto(
    string Id,
    string Question,
    string Answer,
    int DisplayOrder,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record SaveFaqItemRequest(
    string? Id,
    string? Question,
    string? Answer,
    int? DisplayOrder,
    bool IsActive = true);
