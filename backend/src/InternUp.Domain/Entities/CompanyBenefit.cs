using InternUp.Domain.Exceptions;

namespace InternUp.Domain.Entities;

public sealed class CompanyBenefit
{
    public const int MaxLength = 150;

    private CompanyBenefit() { }

    internal CompanyBenefit(string name)
    {
        Name = name;
    }

    public int Id { get; private set; }
    public string CompanyId { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    public static CompanyBenefit Create(string companyId, string name)
    {
        var item = new CompanyBenefit();
        item.Update(companyId, name);
        return item;
    }

    public void Update(string companyId, string name)
    {
        if (string.IsNullOrWhiteSpace(companyId) || string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Një përfitim duhet të ketë kompani dhe emër.");
        }
        if (name.Trim().Length > MaxLength)
        {
            throw new DomainException($"Teksti duhet të ketë deri në {MaxLength} karaktere.");
        }

        CompanyId = companyId.Trim();
        Name = name.Trim();
    }
}
