namespace InternUp.Domain.Entities;

public sealed class InternshipResponsibility
{
    private InternshipResponsibility() { }

    internal InternshipResponsibility(string text)
    {
        Text = text;
    }

    public int Id { get; private set; }
    public string InternshipId { get; private set; } = null!;
    public string Text { get; private set; } = null!;
}
