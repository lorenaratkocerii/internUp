using InternUp.Domain.Exceptions;

namespace InternUp.Domain.Entities;

public sealed class InternshipRequirement
{
    public const int MaxLength = 500;

    private InternshipRequirement() { }

    internal InternshipRequirement(string text)
    {
        Text = text;
    }

    public int Id { get; private set; }
    public string InternshipId { get; private set; } = null!;
    public string Text { get; private set; } = null!;

    public static InternshipRequirement Create(string internshipId, string text)
    {
        var item = new InternshipRequirement();
        item.Update(internshipId, text);
        return item;
    }

    public void Update(string internshipId, string text)
    {
        if (string.IsNullOrWhiteSpace(internshipId) || string.IsNullOrWhiteSpace(text))
        {
            throw new DomainException("Një kërkesë duhet të ketë praktikë dhe tekst.");
        }
        if (text.Trim().Length > MaxLength)
        {
            throw new DomainException($"Teksti duhet të ketë deri në {MaxLength} karaktere.");
        }

        InternshipId = internshipId.Trim();
        Text = text.Trim();
    }
}
