using InternUp.Application.Companies.Dtos;

namespace InternUp.Application.CareerFields.Dtos;

public sealed record RoadmapStepDto(string Title, string Text);

public sealed record CareerFieldDto(
    string Id,
    string Name,
    string Tagline,
    string Description,
    string Image,
    IReadOnlyList<string> Industries,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Skills,
    IReadOnlyList<RoadmapStepDto> Roadmap);

public sealed record CareerFieldSummaryDto(CareerFieldDto Field, int ActivePositions);

public sealed record SkillDemandDto(string Label, int Value);

public sealed record FieldStoryAuthorDto(string Name, string University, string StudyProgram);

public sealed record FieldStoryDto(
    string Id,
    string Title,
    string Excerpt,
    IReadOnlyList<string> Content,
    string Category,
    string CategoryTitle,
    string Field,
    string CoverImage,
    string CoverAlt,
    FieldStoryAuthorDto Author,
    bool Anonymous,
    bool Verified,
    DateTimeOffset? VerifiedAt,
    string? CompanyId,
    string CompanyName,
    string Position,
    int DurationMonths,
    string WorkMode,
    string Location,
    IReadOnlyList<string> Challenges,
    IReadOnlyList<string> Skills,
    DateTimeOffset PublishedAt,
    bool Featured,
    int ViewCount);

public sealed record AdminCareerFieldDto(
    string Id,
    string Name,
    string Tagline,
    string Description,
    string Image,
    string Industries,
    string Roles,
    string Skills,
    string Roadmap,
    int DisplayOrder,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record SaveCareerFieldRequest(
    string? Id,
    string? Name,
    string? Tagline,
    string? Description,
    string? Image,
    string? Industries,
    string? Roles,
    string? Skills,
    string? Roadmap,
    int? DisplayOrder,
    bool IsActive = true);

public sealed record CareerFieldDetailDto(
    CareerFieldDto Field,
    IReadOnlyList<CompanyDto> Companies,
    IReadOnlyList<FieldStoryDto> Stories,
    IReadOnlyList<SkillDemandDto> SkillDemand);
