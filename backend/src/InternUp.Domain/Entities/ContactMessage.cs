using System.Text.RegularExpressions;
using InternUp.Domain.Exceptions;

namespace InternUp.Domain.Entities;

public sealed class ContactMessage
{
    public static readonly string[] Audiences = ["student", "kompani", "universitet", "tjeter"];

    public const int NameMaxLength = 120;
    public const int EmailMaxLength = 150;
    public const int SubjectMaxLength = 150;
    public const int MessageMinLength = 20;
    public const int MessageMaxLength = 1000;

    private ContactMessage() { }

    public string Id { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Audience { get; private set; } = null!;
    public string Subject { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public bool IsRead { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static ContactMessage Create(
        string id,
        string? name,
        string? email,
        string? audience,
        string? subject,
        string? message,
        DateTimeOffset createdAt)
    {
        name = name?.Trim() ?? "";
        email = email?.Trim().ToLowerInvariant() ?? "";
        audience = audience?.Trim().ToLowerInvariant() ?? "";
        subject = subject?.Trim() ?? "";
        message = message?.Trim() ?? "";

        if (name.Length < 2)
        {
            throw new DomainException("Shkruaj emrin tënd.");
        }
        if (name.Length > NameMaxLength)
        {
            throw new DomainException($"Emri mund të ketë deri në {NameMaxLength} karaktere.");
        }
        if (email.Length > EmailMaxLength || !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
        {
            throw new DomainException("Shkruaj një email të vlefshëm.");
        }
        if (!Audiences.Contains(audience))
        {
            throw new DomainException("Zgjidh si na shkruan: student, kompani, universitet ose tjetër.");
        }
        if (subject.Length < 3 || subject.Length > SubjectMaxLength)
        {
            throw new DomainException($"Tema duhet të ketë 3–{SubjectMaxLength} karaktere.");
        }
        if (message.Length < MessageMinLength || message.Length > MessageMaxLength)
        {
            throw new DomainException($"Mesazhi duhet të ketë {MessageMinLength}–{MessageMaxLength} karaktere.");
        }

        return new ContactMessage
        {
            Id = id,
            Name = name,
            Email = email,
            Audience = audience,
            Subject = subject,
            Message = message,
            IsRead = false,
            CreatedAt = createdAt,
        };
    }

    public void MarkAsRead() => IsRead = true;
}
