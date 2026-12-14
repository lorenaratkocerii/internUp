using System.Globalization;
using System.Text.Json;
using InternUp.Application.CareerFields.Dtos;
using InternUp.Application.Companies;
using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using InternUp.Domain.Exceptions;

namespace InternUp.Application.CareerFields;

public sealed class CareerFieldService(
    ICareerFieldRepository fields,
    ICompanyRepository companies,
    IInternshipRepository internships,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICareerFieldUseCases
{
    private const int StoryLimit = 3;
    private const int SkillLimit = 6;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly StringComparer AlbanianOrder = StringComparer.Create(CultureInfo.GetCultureInfo("sq"), false);

    public async Task<IReadOnlyList<CareerFieldSummaryDto>> ListAsync(CancellationToken cancellationToken)
    {
        var allFields = await fields.GetAllAsync(activeOnly: true, cancellationToken);
        var allCompanies = await companies.GetAllAsync(cancellationToken);
        var allInternships = await internships.GetAllAsync(cancellationToken);
        var today = Today();

        return allFields.Select(field =>
        {
            var dto = ToDto(field);
            var activePositions = PositionsInField(dto, allCompanies, allInternships).Count(internship => IsActive(internship, today));
            return new CareerFieldSummaryDto(dto, activePositions);
        }).ToList();
    }

    public async Task<CareerFieldDetailDto> GetAsync(string id, CancellationToken cancellationToken)
    {
        var field = await fields.FindAsync(id.Trim().ToLowerInvariant(), cancellationToken);
        if (field is null || !field.IsActive) throw new NotFoundException($"Fusha \"{id}\" nuk u gjet.");

        var dto = ToDto(field);
        var allCompanies = await companies.GetAllAsync(cancellationToken);
        var allInternships = await internships.GetAllAsync(cancellationToken);
        var positions = PositionsInField(dto, allCompanies, allInternships);
        var today = Today();

        var fieldCompanies = CompaniesInField(dto, allCompanies)
            .Select(company => CompanyMappings.ToDto(company,
                positions.Count(position => position.CompanyId == company.Id && IsActive(position, today))))
            .ToList();
        var stories = (await fields.GetLatestStoriesAsync(field.Name, StoryLimit, cancellationToken))
            .Select(ToStoryDto)
            .ToList();

        return new CareerFieldDetailDto(dto, fieldCompanies, stories, CountSkills(positions));
    }

    public async Task<IReadOnlyList<AdminCareerFieldDto>> GetAllForAdminAsync(CancellationToken cancellationToken) =>
        (await fields.GetAllAsync(activeOnly: false, cancellationToken)).Select(ToAdminDto).ToList();

    public async Task<AdminCareerFieldDto> CreateAsync(SaveCareerFieldRequest request, CancellationToken cancellationToken)
    {
        var id = RequireId(request.Id);
        if (await fields.ExistsAsync(id, cancellationToken)) throw new ConflictException($"Fusha '{id}' ekziston tashmë.");
        var name = Required(request.Name, 100, "Emri");
        if (await fields.NameExistsAsync(name, null, cancellationToken)) throw new ConflictException($"Fusha me emrin '{name}' ekziston tashmë.");
        if (request.DisplayOrder < 0) throw new DomainException("Renditja nuk mund të jetë negative.");

        var field = new CareerField
        {
            Id = id,
            Name = name,
            DisplayOrder = request.DisplayOrder ?? await fields.GetNextDisplayOrderAsync(cancellationToken),
            CreatedAt = timeProvider.GetUtcNow(),
        };
        Apply(field, request);
        fields.Add(field);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToAdminDto(field);
    }

    public async Task<AdminCareerFieldDto> UpdateAsync(string id, SaveCareerFieldRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Id) && !string.Equals(request.Id.Trim(), id, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("ID në trup nuk përputhet me ID-në në adresë.");
        var field = await fields.FindForUpdateAsync(id.Trim().ToLowerInvariant(), cancellationToken)
            ?? throw new NotFoundException($"Fusha '{id}' nuk u gjet.");
        var name = Required(request.Name, 100, "Emri");
        if (await fields.NameExistsAsync(name, field.Id, cancellationToken)) throw new ConflictException($"Fusha me emrin '{name}' ekziston tashmë.");
        if (request.DisplayOrder < 0) throw new DomainException("Renditja nuk mund të jetë negative.");

        if (field.Name != name)
        {
            foreach (var story in await fields.GetStoriesForUpdateAsync(field.Name, cancellationToken)) story.Field = name;
        }
        field.Name = name;
        field.DisplayOrder = request.DisplayOrder ?? field.DisplayOrder;
        Apply(field, request);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToAdminDto(field);
    }

    public async Task<AdminCareerFieldDto> DeactivateAsync(string id, CancellationToken cancellationToken)
    {
        var field = await fields.FindForUpdateAsync(id.Trim().ToLowerInvariant(), cancellationToken)
            ?? throw new NotFoundException($"Fusha '{id}' nuk u gjet.");
        field.IsActive = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToAdminDto(field);
    }

    private static void Apply(CareerField field, SaveCareerFieldRequest request)
    {
        var industries = Lines(request.Industries);
        if (industries.Count == 0) throw new DomainException("Shkruaj të paktën një industri.");

        field.Tagline = Required(request.Tagline, 200, "Slogani");
        field.Description = Required(request.Description, 1000, "Përshkrimi");
        field.Image = Required(request.Image, 300, "Fotografia");
        field.IndustriesJson = JsonSerializer.Serialize(industries, JsonOptions);
        field.RolesJson = JsonSerializer.Serialize(Lines(request.Roles), JsonOptions);
        field.SkillsJson = JsonSerializer.Serialize(Lines(request.Skills), JsonOptions);
        field.RoadmapJson = JsonSerializer.Serialize(ParseRoadmap(request.Roadmap), JsonOptions);
        field.IsActive = request.IsActive;
    }

    private static List<string> Lines(string? value) =>
        (value ?? "").Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static List<RoadmapStepDto> ParseRoadmap(string? value) =>
        Lines(value).Select(line =>
        {
            var parts = line.Split('|', 2);
            if (parts.Length < 2 || parts[0].Trim().Length == 0 || parts[1].Trim().Length == 0)
                throw new DomainException("Çdo hap i rrugës duhet të jetë në formatin \"Titulli | teksti\".");
            return new RoadmapStepDto(parts[0].Trim(), parts[1].Trim());
        }).ToList();

    private static string RequireId(string? value)
    {
        var id = value?.Trim().ToLowerInvariant() ?? "";
        if (id.Length is < 2 or > 100 || id.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '-'))
            throw new DomainException("ID-ja duhet të ketë 2-100 shkronja, numra ose viza.");
        return id;
    }

    private static string Required(string? value, int maxLength, string label)
    {
        var normalized = value?.Trim() ?? "";
        if (normalized.Length == 0 || normalized.Length > maxLength) throw new DomainException($"Fusha {label} duhet të ketë 1-{maxLength} karaktere.");
        return normalized;
    }

    private static AdminCareerFieldDto ToAdminDto(CareerField field) => new(
        field.Id,
        field.Name,
        field.Tagline,
        field.Description,
        field.Image,
        string.Join("\n", ReadList<string>(field.IndustriesJson)),
        string.Join("\n", ReadList<string>(field.RolesJson)),
        string.Join("\n", ReadList<string>(field.SkillsJson)),
        string.Join("\n", ReadList<RoadmapStepDto>(field.RoadmapJson).Select(step => $"{step.Title} | {step.Text}")),
        field.DisplayOrder,
        field.IsActive,
        field.CreatedAt);

    private static List<Company> CompaniesInField(CareerFieldDto field, IEnumerable<Company> allCompanies) =>
        allCompanies.Where(company => field.Industries.Contains(company.Industry)).ToList();

    private static List<Internship> PositionsInField(CareerFieldDto field, IEnumerable<Company> allCompanies, IEnumerable<Internship> allInternships)
    {
        var companyIds = CompaniesInField(field, allCompanies).Select(company => company.Id).ToHashSet();
        return allInternships.Where(internship => companyIds.Contains(internship.CompanyId)).ToList();
    }

    private static IReadOnlyList<SkillDemandDto> CountSkills(IEnumerable<Internship> positions) =>
        positions
            .SelectMany(position => position.Skills.Select(skill => skill.Name))
            .GroupBy(name => name)
            .Select(group => new SkillDemandDto(group.Key, group.Count()))
            .OrderByDescending(skill => skill.Value)
            .ThenBy(skill => skill.Label, AlbanianOrder)
            .Take(SkillLimit)
            .ToList();

    private static bool IsActive(Internship internship, DateOnly today) =>
        internship.GetStatus(today) != ApplicationStatus.Closed;

    private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

    private static CareerFieldDto ToDto(CareerField field) => new(
        field.Id,
        field.Name,
        field.Tagline,
        field.Description,
        field.Image,
        ReadList<string>(field.IndustriesJson),
        ReadList<string>(field.RolesJson),
        ReadList<string>(field.SkillsJson),
        ReadList<RoadmapStepDto>(field.RoadmapJson));

    private static FieldStoryDto ToStoryDto(BlogStory story) => new(
        story.Id,
        story.Title,
        story.Excerpt,
        ReadList<string>(story.ContentJson),
        story.CategoryId,
        story.Category.Title,
        story.Field,
        story.CoverImage,
        story.CoverAlt,
        new FieldStoryAuthorDto(story.Anonymous ? "Student anonim" : story.AuthorName, story.AuthorUniversity, story.AuthorStudyProgram),
        story.Anonymous,
        story.Verified,
        story.VerifiedAt,
        story.CompanyId,
        story.CompanyName,
        story.Position,
        story.DurationMonths,
        story.WorkMode,
        story.Location,
        ReadList<string>(story.ChallengesJson),
        ReadList<string>(story.SkillsJson),
        story.PublishedAt,
        story.Featured,
        story.ViewCount);

    private static IReadOnlyList<T> ReadList<T>(string json) =>
        JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? [];
}
