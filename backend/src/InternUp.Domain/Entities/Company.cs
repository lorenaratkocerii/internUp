using System.Text.RegularExpressions;
using InternUp.Domain.Enums;
using InternUp.Domain.Exceptions;

namespace InternUp.Domain.Entities;

public sealed partial class Company
{
    public const int FirstFoundedYear = 1900;
    public const string DefaultCoverImage = "/images/companies/kreu-kompanite.jpg";
    public const int MaxProfileItems = 20;

    public static readonly IReadOnlyList<string> Sizes =
    [
        "1–10 punonjës",
        "11–50 punonjës",
        "51–200 punonjës",
        "201–500 punonjës",
        "500+ punonjës",
    ];

    private readonly List<CompanyTechnology> _technologies = [];
    private readonly List<CompanyBenefit> _benefits = [];

    private Company() { }

    public string Id { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Industry { get; private set; } = null!;
    public string Location { get; private set; } = null!;
    public string ShortDescription { get; private set; } = string.Empty;
    public bool IsPartner { get; private set; }
    public int DisplayOrder { get; private set; }
    public Guid? OwnerUserId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string History { get; private set; } = string.Empty;
    public int FoundedYear { get; private set; }
    public string Website { get; private set; } = string.Empty;
    public string Size { get; private set; } = string.Empty;
    public WorkMode WorkMode { get; private set; } = WorkMode.Hybrid;
    public string Culture { get; private set; } = string.Empty;
    public string CoverImage { get; private set; } = DefaultCoverImage;
    public string CoverAlt { get; private set; } = string.Empty;
    public string CoverPosition { get; private set; } = "center";
    public string Logo { get; private set; } = string.Empty;
    public IReadOnlyCollection<CompanyTechnology> Technologies => _technologies.AsReadOnly();
    public IReadOnlyCollection<CompanyBenefit> Benefits => _benefits.AsReadOnly();

    public static Company Create(
        string id,
        string name,
        string industry,
        string location,
        string? shortDescription,
        bool isPartner,
        int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new DomainException("Një kompani duhet të ketë id, emër, industri dhe lokacion.");
        }

        var company = new Company { Id = id.Trim() };
        company.Update(name, industry, location, shortDescription, isPartner, displayOrder);
        return company;
    }

    public static Company CreateForOwner(
        string id,
        Guid ownerUserId,
        string? name,
        string? industry,
        string? location,
        string? website,
        string? size,
        int foundedYear,
        int displayOrder)
    {
        var companyName = string.IsNullOrWhiteSpace(name) ? "Kompania ime" : name.Trim();
        var company = Create(
            id,
            companyName,
            string.IsNullOrWhiteSpace(industry) ? "Tjetër" : industry,
            string.IsNullOrWhiteSpace(location) ? "Prishtinë" : location,
            $"Praktika profesionale te {companyName}.",
            false,
            displayOrder);
        company.OwnerUserId = ownerUserId;
        company.Description = $"{companyName} ofron praktika për studentët përmes InternUp. Plotëso profilin që studentët ta njohin më mirë kompaninë.";
        company.FoundedYear = foundedYear;
        company.Website = website?.Trim() ?? string.Empty;
        company.Size = NormalizeSize(size) is { } normalized && Sizes.Contains(normalized) ? normalized : Sizes[0];
        company.CoverAlt = $"Kompania {companyName}";
        return company;
    }

    public void Update(
        string name,
        string industry,
        string location,
        string? shortDescription,
        bool isPartner,
        int displayOrder)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(industry) || string.IsNullOrWhiteSpace(location))
        {
            throw new DomainException("Një kompani duhet të ketë id, emër, industri dhe lokacion.");
        }

        Name = name.Trim();
        Industry = industry.Trim();
        Location = location.Trim();
        ShortDescription = shortDescription?.Trim() ?? string.Empty;
        IsPartner = isPartner;
        DisplayOrder = displayOrder;
    }

    public void UpdateProfile(
        string? name,
        string? shortDescription,
        string? description,
        string? location,
        string? website,
        string? industry,
        int? foundedYear,
        string? size,
        string? logo,
        string? history,
        string? culture,
        string? workMode,
        string? coverImage,
        string? coverAlt,
        IEnumerable<string> technologies,
        IEnumerable<string> benefits,
        int currentYear)
    {
        var trimmedName = name?.Trim() ?? string.Empty;
        var trimmedShort = shortDescription?.Trim() ?? string.Empty;
        var trimmedDescription = description?.Trim() ?? string.Empty;
        var trimmedWebsite = website?.Trim() ?? string.Empty;
        var trimmedCoverAlt = coverAlt?.Trim() ?? string.Empty;
        var normalizedSize = NormalizeSize(size);
        var technologyNames = Distinct(technologies).ToList();
        var benefitNames = Distinct(benefits).ToList();

        if (trimmedName.Length < 2) throw new DomainException("Emri duhet të ketë të paktën 2 karaktere.");
        if (trimmedShort.Length == 0) throw new DomainException("Plotëso fushën \"Përshkrimi i shkurtër\".");
        if (trimmedShort.Length > 160) throw new DomainException("Përshkrimi i shkurtër duhet të ketë deri në 160 karaktere.");
        if (trimmedDescription.Length < 30) throw new DomainException("Përshkrimi duhet të ketë të paktën 30 karaktere.");
        if (string.IsNullOrWhiteSpace(location)) throw new DomainException("Plotëso fushën \"Lokacioni\".");
        if (string.IsNullOrWhiteSpace(industry)) throw new DomainException("Plotëso fushën \"Industria\".");
        if (trimmedWebsite.Length > 0 && !WebsitePattern().IsMatch(trimmedWebsite))
            throw new DomainException("Website duhet të fillojë me https:// ose http://.");
        if (foundedYear is not { } year || year < FirstFoundedYear || year > currentYear)
            throw new DomainException($"Shkruaj një vit themelimi nga {FirstFoundedYear} deri në {currentYear}.");
        if (normalizedSize is null || !Sizes.Contains(normalizedSize)) throw new DomainException("Zgjidh madhësinë nga lista.");
        if (string.IsNullOrWhiteSpace(workMode)) throw new DomainException("Zgjidh mënyrën e punës.");
        var parsedWorkMode = WorkModeExtensions.Parse(workMode.Trim());
        if (trimmedCoverAlt.Length > 300) throw new DomainException("Përshkrimi i kopertinës duhet të ketë deri në 300 karaktere.");
        if (technologyNames.Count > MaxProfileItems || benefitNames.Count > MaxProfileItems)
            throw new DomainException($"Shto deri në {MaxProfileItems} teknologji dhe {MaxProfileItems} përfitime.");
        if (technologyNames.Any(item => item.Length > CompanyTechnology.MaxLength))
            throw new DomainException($"Çdo teknologji duhet të ketë deri në {CompanyTechnology.MaxLength} karaktere.");
        if (benefitNames.Any(item => item.Length > CompanyBenefit.MaxLength))
            throw new DomainException($"Çdo përfitim duhet të ketë deri në {CompanyBenefit.MaxLength} karaktere.");

        Name = trimmedName;
        ShortDescription = trimmedShort;
        Description = trimmedDescription;
        Location = location.Trim();
        Website = trimmedWebsite;
        Industry = industry.Trim();
        FoundedYear = year;
        Size = normalizedSize;
        Logo = logo?.Trim() ?? string.Empty;
        History = history?.Trim() ?? string.Empty;
        Culture = culture?.Trim() ?? string.Empty;
        WorkMode = parsedWorkMode;
        CoverImage = string.IsNullOrWhiteSpace(coverImage) ? DefaultCoverImage : coverImage.Trim();
        CoverAlt = trimmedCoverAlt.Length > 0 ? trimmedCoverAlt : $"Kompania {trimmedName}";
        _technologies.Clear();
        _technologies.AddRange(technologyNames.Select(item => new CompanyTechnology(item)));
        _benefits.Clear();
        _benefits.AddRange(benefitNames.Select(item => new CompanyBenefit(item)));
    }

    public void UpdateDetails(
        string? description,
        string? history,
        int foundedYear,
        string? website,
        string? size,
        WorkMode workMode,
        string? culture,
        string? coverImage,
        string? coverAlt,
        string? coverPosition,
        IEnumerable<string> technologies,
        IEnumerable<string> benefits)
    {
        UpdateAbout(description, history, foundedYear, website, size, workMode, culture, coverImage, coverAlt, coverPosition);
        _technologies.Clear();
        _technologies.AddRange(Distinct(technologies).Select(item => new CompanyTechnology(item)));
        _benefits.Clear();
        _benefits.AddRange(Distinct(benefits).Select(item => new CompanyBenefit(item)));
    }

    public void UpdateAbout(
        string? description,
        string? history,
        int foundedYear,
        string? website,
        string? size,
        WorkMode workMode,
        string? culture,
        string? coverImage,
        string? coverAlt,
        string? coverPosition)
    {
        Description = description?.Trim() ?? string.Empty;
        History = history?.Trim() ?? string.Empty;
        FoundedYear = foundedYear;
        Website = website?.Trim() ?? string.Empty;
        Size = NormalizeSize(size) ?? string.Empty;
        WorkMode = workMode;
        Culture = culture?.Trim() ?? string.Empty;
        CoverImage = string.IsNullOrWhiteSpace(coverImage) ? DefaultCoverImage : coverImage.Trim();
        CoverAlt = coverAlt?.Trim() ?? string.Empty;
        CoverPosition = string.IsNullOrWhiteSpace(coverPosition) ? "center" : coverPosition.Trim();
    }

    public bool IsOwnedBy(Guid userId) => OwnerUserId == userId;

    public static string? NormalizeSize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var compact = SizeSuffixPattern().Replace(value, string.Empty).Replace('-', '–').Trim();
        return Sizes.FirstOrDefault(size => size.StartsWith($"{compact} ", StringComparison.Ordinal)) ?? value.Trim();
    }

    private static IEnumerable<string> Distinct(IEnumerable<string> values) =>
        values.Select(value => value.Trim()).Where(value => value.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase);

    [GeneratedRegex(@"^https?://[^\s.]+(\.[^\s.]+)+", RegexOptions.IgnoreCase)]
    private static partial Regex WebsitePattern();

    [GeneratedRegex(@"\s*punonjës\s*", RegexOptions.IgnoreCase)]
    private static partial Regex SizeSuffixPattern();
}
