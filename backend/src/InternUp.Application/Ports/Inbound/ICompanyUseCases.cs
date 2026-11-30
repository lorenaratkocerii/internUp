using InternUp.Application.Companies.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface ICompanyUseCases
{
    Task<IReadOnlyList<CompanyDto>> ListCompaniesAsync(CancellationToken cancellationToken);
    Task<CompanyDto> GetCompanyAsync(string id, CancellationToken cancellationToken);
    Task<IReadOnlyList<InternshipDto>> ListCompanyInternshipsAsync(string companyId, CancellationToken cancellationToken);
    Task<IReadOnlyList<InternshipDto>> ListInternshipsAsync(CancellationToken cancellationToken);
    Task<InternshipDto> GetInternshipAsync(string id, CancellationToken cancellationToken);
}
