namespace InternUp.Domain.Entities;

public sealed class CompanyBenefit
{
    private CompanyBenefit() { }

    internal CompanyBenefit(string name)
    {
        Name = name;
    }

    public int Id { get; private set; }
    public string CompanyId { get; private set; } = null!;
    public string Name { get; private set; } = null!;
}
