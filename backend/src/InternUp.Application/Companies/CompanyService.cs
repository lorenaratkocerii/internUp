using InternUp.Application.Companies.Dtos;
using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;

namespace InternUp.Application.Companies;

public sealed class CompanyService(
    ICompanyRepository companies,
    IInternshipRepository internships,
    TimeProvider timeProvider) : ICompanyUseCases
{
    public async Task<IReadOnlyList<CompanyDto>> ListCompaniesAsync(CancellationToken cancellationToken)
    {
        var all = await companies.GetAllAsync(cancellationToken);
        var allInternships = await internships.GetAllAsync(cancellationToken);
        var today = Today();
        var active = allInternships
            .Where(internship => internship.GetStatus(today) != ApplicationStatus.Closed)
            .GroupBy(internship => internship.CompanyId)
            .ToDictionary(group => group.Key, group => group.Count());
        return all.Select(company => CompanyMappings.ToDto(company, active.GetValueOrDefault(company.Id))).ToList();
    }

    public async Task<CompanyDto> GetCompanyAsync(string id, CancellationToken cancellationToken)
    {
        var company = await FindCompanyOrThrowAsync(id, cancellationToken);
        var own = await internships.GetByCompanyAsync(company.Id, cancellationToken);
        return CompanyMappings.ToDto(company, CountActive(own));
    }

    public async Task<IReadOnlyList<InternshipDto>> ListCompanyInternshipsAsync(string companyId, CancellationToken cancellationToken)
    {
        var company = await FindCompanyOrThrowAsync(companyId, cancellationToken);
        var today = Today();
        return (await internships.GetByCompanyAsync(company.Id, cancellationToken))
            .Select(internship => CompanyMappings.ToDto(internship, company.Name, today))
            .ToList();
    }

    public async Task<IReadOnlyList<InternshipDto>> ListInternshipsAsync(CancellationToken cancellationToken)
    {
        var today = Today();
        return (await internships.GetAllAsync(cancellationToken))
            .Select(internship => CompanyMappings.ToDto(internship, internship.Company.Name, today))
            .ToList();
    }

    public async Task<InternshipDto> GetInternshipAsync(string id, CancellationToken cancellationToken)
    {
        var internship = await internships.FindDetailedAsync(id.Trim(), cancellationToken)
            ?? throw new NotFoundException($"Praktika \"{id}\" nuk u gjet.");
        return CompanyMappings.ToDto(internship, internship.Company.Name, Today());
    }

    private async Task<Company> FindCompanyOrThrowAsync(string id, CancellationToken cancellationToken) =>
        await companies.FindAsync(id.Trim(), cancellationToken)
            ?? throw new NotFoundException($"Kompania \"{id}\" nuk u gjet.");

    private int CountActive(IEnumerable<Internship> own)
    {
        var today = Today();
        return own.Count(internship => internship.GetStatus(today) != ApplicationStatus.Closed);
    }

    private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
}
