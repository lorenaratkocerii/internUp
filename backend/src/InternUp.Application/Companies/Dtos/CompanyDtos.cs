namespace InternUp.Application.Companies.Dtos;

public sealed record CompanyDto(
    string Id,
    string Name,
    string ShortDescription,
    string Description,
    string History,
    int FoundedYear,
    string Location,
    string Website,
    string Industry,
    string Size,
    string WorkMode,
    IReadOnlyList<string> Technologies,
    string Culture,
    IReadOnlyList<string> Benefits,
    string CoverImage,
    string CoverAlt,
    string CoverPosition,
    string Logo,
    int ActivePositions);

public sealed record InternshipDto(
    string Id,
    string Title,
    string CompanyId,
    string Company,
    string Location,
    string WorkMode,
    int DurationMonths,
    string Schedule,
    bool Paid,
    decimal? Stipend,
    string Description,
    IReadOnlyList<string> Responsibilities,
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> Skills,
    DateOnly OpensAt,
    DateOnly ClosesAt,
    int Seats,
    bool Featured,
    string Status,
    bool CanApply);

public sealed record UpdateCompanyProfileRequest(
    string? Name,
    string? ShortDescription,
    string? Description,
    string? Location,
    string? Website,
    string? Industry,
    int? FoundedYear,
    string? Size,
    string? Logo,
    string? History,
    string? Culture,
    string? WorkMode,
    string? CoverImage,
    string? CoverAlt,
    IReadOnlyList<string>? Technologies,
    IReadOnlyList<string>? Benefits);

public sealed record SaveInternshipRequest(
    string? Title,
    string? Description,
    IReadOnlyList<string>? Responsibilities,
    IReadOnlyList<string>? Requirements,
    IReadOnlyList<string>? Skills,
    string? Location,
    string? WorkMode,
    int? DurationMonths,
    string? Schedule,
    int? Seats,
    bool Paid,
    decimal? Stipend,
    DateOnly? OpensAt,
    DateOnly? ClosesAt);

public sealed record ApplicationStudentDto(
    string Email,
    string Name,
    string University,
    string Major,
    string City,
    IReadOnlyList<string> Skills);

public sealed record CompanyApplicationDto(
    string Id,
    string InternshipId,
    string CompanyId,
    string PositionTitle,
    string CompanyName,
    ApplicationStudentDto Student,
    string Cv,
    string CoverLetter,
    string Message,
    string Status,
    DateTimeOffset SubmittedAt,
    DateTimeOffset UpdatedAt,
    string? VerifiedBy,
    bool PositionExists = true);

public sealed record DecideApplicationRequest(string? Status);
