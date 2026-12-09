namespace InternUp.Application.Universities.Dtos;

public sealed record UniversityRepresentativeDto(string? Name, string? Title, string? Email);

public sealed record UniversityStudentApplicationDto(string Id, string StudentEmail, string Status);

public sealed record UniversityDto(
    string Id,
    string Name,
    string ShortName,
    string Type,
    string City,
    string Logo,
    string Photo,
    string Website,
    IReadOnlyList<string> EmailDomains,
    string Description,
    IReadOnlyList<string> Aliases,
    UniversityRepresentativeDto? Representative,
    int DisplayOrder,
    int VerifiedCount = 0);

public sealed record UniversityListDto(IReadOnlyList<UniversityDto> Items, int TotalCount, int Page, int PageSize, int TotalPages);

public sealed record SaveUniversityRequest(
    string? Id,
    string Name,
    string? ShortName,
    string Type,
    string City,
    string? Logo,
    string? Photo,
    string? Website,
    IReadOnlyList<string>? EmailDomains,
    string? Description,
    IReadOnlyList<string>? Aliases,
    UniversityRepresentativeDto? Representative,
    int? DisplayOrder);

public sealed record AdminUniversityDto(
    string Id,
    string Name,
    string ShortName,
    string Type,
    string City,
    string Logo,
    string Photo,
    string Website,
    string Description,
    string EmailDomains,
    string Aliases,
    string RepresentativeName,
    string RepresentativeTitle,
    string RepresentativeEmail,
    int DisplayOrder,
    bool IsActive,
    int VerifiedCount,
    int PendingCount);

public sealed record SaveAdminUniversityRequest(
    string? Id,
    string? Name,
    string? ShortName,
    string? Type,
    string? City,
    string? Logo,
    string? Photo,
    string? Website,
    string? Description,
    string? EmailDomains,
    string? Aliases,
    string? RepresentativeName,
    string? RepresentativeTitle,
    string? RepresentativeEmail,
    int? DisplayOrder,
    bool? IsActive);
