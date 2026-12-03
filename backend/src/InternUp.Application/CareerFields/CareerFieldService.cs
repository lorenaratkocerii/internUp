using System.Globalization;
using System.Text.Json;
using InternUp.Application.CareerFields.Dtos;
using InternUp.Application.Companies;
using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;

namespace InternUp.Application.CareerFields;

public sealed class CareerFieldService(
    ICareerFieldRepository fields,
    ICompanyRepository companies,
    IInternshipRepository internships,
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
