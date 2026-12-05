using InternUp.Application.Companies.Dtos;
using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using InternUp.Domain.Exceptions;

namespace InternUp.Application.Companies;

public sealed class CompanyWorkspaceService(
    ICompanyRepository companies,
    IInternshipRepository internships,
    ICompanyAccountRepository accounts,
    IStudentApplicationRepository applications,
    IInternshipProgressRepository progress,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICompanyWorkspaceUseCases
{
    private const int MaxIdLength = 100;

    public async Task<CompanyDto> GetMyCompanyAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        return await ToDtoAsync(company, cancellationToken);
    }

    public async Task<CompanyDto> UpdateMyCompanyAsync(
        Guid userId,
        string email,
        UpdateCompanyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        company.UpdateProfile(
            request.Name,
            request.ShortDescription,
            request.Description,
            request.Location,
            request.Website,
            request.Industry,
            request.FoundedYear,
            request.Size,
            request.Logo,
            request.History,
            request.Culture,
            request.WorkMode,
            request.CoverImage,
            request.CoverAlt,
            request.Technologies ?? [],
            request.Benefits ?? [],
            timeProvider.GetLocalNow().Year);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(company, cancellationToken);
    }

    public async Task<IReadOnlyList<InternshipDto>> ListMyInternshipsAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        var today = Today();
        return (await internships.GetByCompanyAsync(company.Id, cancellationToken))
            .Select(internship => CompanyMappings.ToDto(internship, company.Name, today))
            .ToList();
    }

    public async Task<InternshipDto> CreateInternshipAsync(
        Guid userId,
        string email,
        SaveInternshipRequest request,
        CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        var draft = InternshipDraft.From(request);
        var id = $"{Slug.From(draft.Title, 50)}-{ToBase36(timeProvider.GetUtcNow().ToUnixTimeMilliseconds())}";
        if (await internships.ExistsAsync(id, cancellationToken))
        {
            throw new ConflictException("Një pozitë me këtë id ekziston tashmë. Provo përsëri.");
        }
        return await AddInternshipAsync(company, id, draft, cancellationToken);
    }

    public async Task<InternshipDto> SaveInternshipAsync(
        Guid userId,
        string email,
        string internshipId,
        SaveInternshipRequest request,
        CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        var id = internshipId.Trim();
        if (id.Length is 0 or > MaxIdLength || !id.All(character => character is (>= 'a' and <= 'z') or (>= '0' and <= '9') or '-'))
        {
            throw new DomainException("ID e pozitës duhet të ketë vetëm shkronja të vogla, numra dhe viza.");
        }

        var draft = InternshipDraft.From(request);
        var internship = await internships.FindDetailedAsync(id, cancellationToken);
        if (internship is null)
        {
            return await AddInternshipAsync(company, id, draft, cancellationToken);
        }

        EnsureOwned(company, internship);
        internship.Update(
            draft.Title,
            company.Id,
            draft.Location,
            draft.WorkMode,
            draft.DurationMonths,
            draft.Schedule,
            draft.Paid,
            draft.Stipend,
            draft.Description,
            draft.OpensAt,
            draft.ClosesAt,
            draft.Seats,
            internship.Featured,
            internship.DisplayOrder);
        internship.ReplaceDetails(draft.Skills, draft.Responsibilities, draft.Requirements);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CompanyMappings.ToDto(internship, company.Name, Today());
    }

    public async Task DeleteInternshipAsync(Guid userId, string email, string internshipId, CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        var internship = await internships.FindDetailedAsync(internshipId.Trim(), cancellationToken)
            ?? throw new NotFoundException("Kjo pozitë nuk ekziston më.");
        EnsureOwned(company, internship);
        internships.Remove(internship);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CompanyApplicationDto>> ListApplicationsAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        return (await applications.GetForCompanyAsync(company.Id, cancellationToken))
            .Select(CompanyMappings.ToDto)
            .ToList();
    }

    public async Task<CompanyApplicationDto> DecideApplicationAsync(
        Guid userId,
        string email,
        string applicationId,
        DecideApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var company = await EnsureCompanyAsync(userId, email, cancellationToken);
        var status = request.Status?.Trim() ?? string.Empty;
        var application = await applications.FindAsync(applicationId.Trim(), cancellationToken)
            ?? throw new NotFoundException("Ky aplikim nuk ekziston.");
        var internship = await internships.FindAsync(application.InternshipId, cancellationToken)
            ?? throw new NotFoundException("Pozita e këtij aplikimi nuk ekziston më.");
        EnsureOwned(company, internship);

        if (status == CandidateStatus.Accepted
            && await applications.CountAcceptedAsync(internship.Id, cancellationToken) >= internship.Seats)
        {
            throw new ConflictException(
                $"Të gjitha {internship.Seats} vendet për \"{internship.Title}\" janë plotësuar. Rrit numrin e vendeve te pozita për të pranuar më shumë.");
        }

        var now = timeProvider.GetUtcNow();
        application.ChangeStatus(status, now);
        if (status == CandidateStatus.Accepted)
        {
            await StartProgressAsync(application, internship, company, now, cancellationToken);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var view = await applications.FindViewAsync(application.Id, cancellationToken)
            ?? throw new NotFoundException("Ky aplikim nuk ekziston.");
        return CompanyMappings.ToDto(view);
    }

    private async Task<Company> EnsureCompanyAsync(Guid userId, string email, CancellationToken cancellationToken)
    {
        var owned = await companies.FindByOwnerAsync(userId, cancellationToken);
        if (owned is not null) return owned;

        var id = AccountCompanyId(email);
        if (await companies.ExistsAsync(id, cancellationToken))
        {
            throw new ConflictException("Ekziston tashmë një kompani me këtë id që nuk i përket llogarisë sate.");
        }

        var profile = await accounts.FindProfileAsync(userId, cancellationToken)
            ?? throw new ForbiddenException("Llogaria nuk ka profil kompanie.");
        var company = Company.CreateForOwner(
            id,
            userId,
            profile.CompanyName,
            profile.Industry,
            profile.City,
            profile.Website,
            profile.Size,
            timeProvider.GetLocalNow().Year,
            await companies.CountAsync(cancellationToken) + 1);
        companies.Add(company);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return company;
        }
        catch (ConflictException)
        {
            var created = await companies.FindByOwnerAsync(userId, cancellationToken);
            if (created is null) throw;
            return created;
        }
    }

    private async Task<InternshipDto> AddInternshipAsync(Company company, string id, InternshipDraft draft, CancellationToken cancellationToken)
    {
        var internship = Internship.Create(
            id,
            draft.Title,
            company.Id,
            draft.Location,
            draft.WorkMode,
            draft.DurationMonths,
            draft.Schedule,
            draft.Paid,
            draft.Stipend,
            draft.Description,
            [],
            draft.OpensAt,
            draft.ClosesAt,
            draft.Seats,
            false,
            await internships.GetFirstDisplayOrderAsync(cancellationToken) - 1);
        internship.ReplaceDetails(draft.Skills, draft.Responsibilities, draft.Requirements);
        internships.Add(internship);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CompanyMappings.ToDto(internship, company.Name, Today());
    }

    private async Task StartProgressAsync(
        StudentApplication application,
        Internship internship,
        Company company,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var current = await progress.FindAsync(application.StudentUserId, cancellationToken);
        if (current is null)
        {
            current = new StudentInternshipProgress { UserId = application.StudentUserId };
            progress.Add(current);
        }
        current.InternshipTitle = internship.Title;
        current.CompanyName = company.Name;
        current.StartDate = Today();
        current.DurationWeeks = Math.Max(1, internship.DurationMonths * 4);
        current.CurrentWeek = 1;
        current.UpdatedAt = now;
    }

    private async Task<CompanyDto> ToDtoAsync(Company company, CancellationToken cancellationToken)
    {
        var today = Today();
        var own = await internships.GetByCompanyAsync(company.Id, cancellationToken);
        return CompanyMappings.ToDto(company, own.Count(internship => internship.GetStatus(today) != ApplicationStatus.Closed));
    }

    private static void EnsureOwned(Company company, Internship internship)
    {
        if (internship.CompanyId != company.Id)
        {
            throw new ForbiddenException("Ky burim i përket një kompanie tjetër.");
        }
    }

    private static string AccountCompanyId(string email)
    {
        var slug = Slug.From(email.Trim().ToLowerInvariant(), MaxIdLength - "kompani-".Length);
        if (slug.Length == 0) throw new ForbiddenException("Llogaria nuk ka email të vlefshëm.");
        return $"kompani-{slug}";
    }

    private static string ToBase36(long value)
    {
        const string digits = "0123456789abcdefghijklmnopqrstuvwxyz";
        var result = new Stack<char>();
        do
        {
            result.Push(digits[(int)(value % 36)]);
            value /= 36;
        } while (value > 0);
        return new string([.. result]);
    }

    private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
}
