using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Application.Universities.Dtos;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using InternUp.Domain.Exceptions;
using InternUp.Domain.Search;

namespace InternUp.Application.Universities;

public sealed class UniversityService(
    IUniversityRepository universities,
    IVerificationRepository verifications,
    IStudentApplicationRepository applications,
    IUnitOfWork unitOfWork) : IUniversityUseCases
{
    public async Task<UniversityListDto> SearchAsync(
        string? query,
        string? type,
        string? city,
        int? page,
        int? pageSize,
        CancellationToken cancellationToken)
    {
        var criteria = UniversitySearchCriteria.Create(query, type, city, page, pageSize);
        var items = await universities.SearchAsync(criteria, cancellationToken);
        var totalCount = await universities.CountAsync(criteria, cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)criteria.PageSize);
        var verified = await verifications.CountByUniversityAsync(VerificationStatus.Verified, cancellationToken);
        return new UniversityListDto(
            items.Select(university => ToDto(university) with { VerifiedCount = verified.GetValueOrDefault(university.Id) }).ToList(),
            totalCount,
            criteria.Page,
            criteria.PageSize,
            totalPages);
    }

    public async Task<UniversityDto> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var university = await FindOrThrowAsync(id, cancellationToken);
        var verified = await verifications.CountByUniversityAsync(VerificationStatus.Verified, cancellationToken);
        return ToDto(university) with { VerifiedCount = verified.GetValueOrDefault(university.Id) };
    }

    public async Task<UniversityDto> CreateAsync(SaveUniversityRequest request, CancellationToken cancellationToken)
    {
        var id = RequireId(request.Id);
        if (await universities.ExistsAsync(id, cancellationToken))
        {
            throw new ConflictException($"Universiteti me id \"{id}\" ekziston tashmë.");
        }

        var university = University.Create(
            id,
            request.Name,
            request.ShortName,
            UniversityTypeExtensions.Parse(request.Type),
            request.City,
            request.Logo,
            request.Photo,
            request.Website,
            request.Description,
            request.EmailDomains,
            request.Aliases,
            request.Representative?.Name,
            request.Representative?.Title,
            request.Representative?.Email,
            request.DisplayOrder ?? await universities.GetNextDisplayOrderAsync(cancellationToken));
        await EnsureNameIsFreeAsync(university.Name, null, cancellationToken);
        universities.Add(university);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(university);
    }

    public async Task<UniversityDto> CreateForRepresentativeAsync(SaveUniversityRequest request, CancellationToken cancellationToken)
    {
        var university = await CreateAsync(request, cancellationToken);
        var created = await FindOrThrowAsync(university.Id, cancellationToken);
        created.SetActive(false);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(created);
    }

    public async Task<UniversityDto> UpdateAsync(string id, SaveUniversityRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Id) && !string.Equals(request.Id.Trim(), id, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("ID në trup nuk përputhet me ID-në në adresë.");
        }

        var university = await FindOrThrowAsync(id, cancellationToken);
        university.Update(
            request.Name,
            request.ShortName,
            UniversityTypeExtensions.Parse(request.Type),
            request.City,
            request.Logo,
            request.Photo,
            request.Website,
            request.Description,
            request.EmailDomains,
            request.Aliases,
            request.Representative?.Name,
            request.Representative?.Title,
            request.Representative?.Email,
            request.DisplayOrder ?? university.DisplayOrder);
        await EnsureNameIsFreeAsync(university.Name, university.Id, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(university);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var university = await FindOrThrowAsync(id, cancellationToken);
        var criteria = VerificationSearchCriteria.Create(university.Id, null, null, null, null);
        if (await verifications.CountAsync(criteria, cancellationToken) > 0)
        {
            throw new ConflictException("Ky universitet ka kërkesa për verifikim të studentëve, prandaj nuk mund të fshihet. Mund ta çaktivizosh në vend të fshirjes.");
        }

        universities.Remove(university);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminUniversityDto>> GetAllForAdminAsync(CancellationToken cancellationToken)
    {
        var all = await universities.GetAllAsync(cancellationToken);
        var verified = await verifications.CountByUniversityAsync(VerificationStatus.Verified, cancellationToken);
        var pending = await verifications.CountByUniversityAsync(VerificationStatus.Pending, cancellationToken);
        return all
            .Select(university => ToAdminDto(
                ToDto(university),
                university.IsActive,
                verified.GetValueOrDefault(university.Id),
                pending.GetValueOrDefault(university.Id)))
            .ToList();
    }

    public async Task<AdminUniversityDto> CreateForAdminAsync(SaveAdminUniversityRequest request, CancellationToken cancellationToken)
    {
        var university = await CreateAsync(
            new SaveUniversityRequest(
                request.Id,
                request.Name ?? "",
                request.ShortName,
                request.Type ?? "",
                request.City ?? "",
                request.Logo,
                request.Photo,
                request.Website,
                Lines(request.EmailDomains),
                request.Description,
                Lines(request.Aliases),
                Representative(request),
                request.DisplayOrder > 0 ? request.DisplayOrder : null),
            cancellationToken);
        if (request.IsActive == false)
        {
            var created = await FindOrThrowAsync(university.Id, cancellationToken);
            created.SetActive(false);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        return ToAdminDto(university, request.IsActive ?? true, 0, 0);
    }

    public async Task<AdminUniversityDto> UpdateForAdminAsync(string id, SaveAdminUniversityRequest request, CancellationToken cancellationToken)
    {
        var current = await FindOrThrowAsync(id, cancellationToken);
        if (request.IsActive is bool isActive)
        {
            current.SetActive(isActive);
        }
        var university = await UpdateAsync(
            id,
            new SaveUniversityRequest(
                request.Id,
                request.Name ?? "",
                request.ShortName,
                request.Type ?? "",
                request.City ?? "",
                request.Logo,
                request.Photo,
                request.Website,
                Lines(request.EmailDomains),
                request.Description,
                Lines(request.Aliases),
                request.RepresentativeName == null && request.RepresentativeTitle == null && request.RepresentativeEmail == null
                    ? new UniversityRepresentativeDto(current.RepresentativeName, current.RepresentativeTitle, current.RepresentativeEmail)
                    : Representative(request),
                request.DisplayOrder > 0 ? request.DisplayOrder : current.DisplayOrder),
            cancellationToken);
        return ToAdminDto(
            university,
            current.IsActive,
            await CountVerificationsAsync(university.Id, "verified", cancellationToken),
            await CountVerificationsAsync(university.Id, "pending", cancellationToken));
    }

    public Task DeleteForAdminAsync(string id, CancellationToken cancellationToken) =>
        DeleteAsync(id, cancellationToken);

    public async Task<bool> CanRepresentativeManageAsync(string? universityId, Guid userId, string email, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(universityId))
        {
            return false;
        }

        var ownId = await FindRepresentedUniversityIdAsync(userId, email, cancellationToken);
        return ownId != null && ownId == universityId.Trim().ToLowerInvariant();
    }

    public async Task<string?> FindRepresentedUniversityIdAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var account = await universities.FindAccountAsync(userId, cancellationToken);
        if (account == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(account.UniversityId))
        {
            return $"universitet-{Slug(email)}";
        }

        var universityId = account.UniversityId.Trim().ToLowerInvariant();
        var university = await universities.FindAsync(universityId, cancellationToken);
        return university != null && HasOfficialEmail(university, email) ? universityId : null;
    }

    public async Task<IReadOnlyList<UniversityStudentApplicationDto>> GetStudentApplicationsAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var universityId = await FindRepresentedUniversityIdAsync(userId, email, cancellationToken)
            ?? throw new ForbiddenException("Llogaria e universitetit nuk është aprovuar ende.");
        return await applications.GetForUniversityAsync(universityId, cancellationToken);
    }

    private static bool HasOfficialEmail(University university, string email)
    {
        var domains = university.EmailDomains.Select(domain => domain.Domain.Trim().ToLowerInvariant()).ToList();
        if (!domains.Any(IsStudentDomain))
        {
            return false;
        }

        var emailDomain = email.Trim().ToLowerInvariant().Split('@').ElementAtOrDefault(1) ?? "";
        return domains.Any(domain => !IsStudentDomain(domain) && domain == emailDomain);
    }

    private static bool IsStudentDomain(string domain) => domain.StartsWith("student.", StringComparison.Ordinal);

    private static string Slug(string value)
    {
        var withoutAccents = new string(value.Normalize(NormalizationForm.FormD)
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .ToArray());
        return Regex.Replace(withoutAccents.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
    }

    private static List<string> Lines(string? value) =>
        (value ?? "")
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

    private static UniversityRepresentativeDto Representative(SaveAdminUniversityRequest request) =>
        new(request.RepresentativeName, request.RepresentativeTitle, request.RepresentativeEmail);

    private Task<int> CountVerificationsAsync(string universityId, string status, CancellationToken cancellationToken) =>
        verifications.CountAsync(VerificationSearchCriteria.Create(universityId, null, status, null, null), cancellationToken);

    private static AdminUniversityDto ToAdminDto(UniversityDto university, bool isActive, int verifiedCount, int pendingCount) => new(
        university.Id,
        university.Name,
        university.ShortName,
        university.Type,
        university.City,
        university.Logo,
        university.Photo,
        university.Website,
        university.Description,
        string.Join("\n", university.EmailDomains),
        string.Join("\n", university.Aliases),
        university.Representative?.Name ?? "",
        university.Representative?.Title ?? "",
        university.Representative?.Email ?? "",
        university.DisplayOrder,
        isActive,
        verifiedCount,
        pendingCount);

    private async Task<University> FindOrThrowAsync(string id, CancellationToken cancellationToken) =>
        await universities.FindAsync(id.Trim().ToLowerInvariant(), cancellationToken)
            ?? throw new NotFoundException($"Universiteti \"{id}\" nuk u gjet.");

    private async Task EnsureNameIsFreeAsync(string? name, string? exceptId, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(name) && await universities.NameExistsAsync(name, exceptId, cancellationToken))
        {
            throw new ConflictException($"Një universitet me emrin \"{name.Trim()}\" ekziston tashmë.");
        }
    }

    private static string RequireId(string? id) =>
        string.IsNullOrWhiteSpace(id) ? throw new DomainException("ID është e detyrueshme.") : id.Trim().ToLowerInvariant();

    private static UniversityDto ToDto(University university) => new(
        university.Id,
        university.Name,
        university.ShortName,
        university.Type.ToDisplay(),
        university.City,
        university.Logo,
        university.Photo,
        university.Website,
        university.EmailDomains.OrderBy(domain => domain.Id).Select(domain => domain.Domain).ToList(),
        university.Description,
        university.Aliases.OrderBy(alias => alias.Id).Select(alias => alias.Name).ToList(),
        university.HasRepresentative
            ? new UniversityRepresentativeDto(
                university.RepresentativeName,
                university.RepresentativeTitle,
                university.RepresentativeEmail)
            : null,
        university.DisplayOrder);
}
