namespace InternUp.Application.Contact.Dtos;

public sealed record SendContactMessageRequest(string? Name, string? Email, string? Audience, string? Subject, string? Message);

public sealed record ContactMessageDto(string Id, string Name, string Email, string Audience, string Subject,
    string Message, bool IsRead, DateTimeOffset CreatedAt);
