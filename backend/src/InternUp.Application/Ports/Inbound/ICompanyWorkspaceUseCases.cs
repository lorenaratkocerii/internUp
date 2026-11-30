using InternUp.Application.Companies.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface ICompanyWorkspaceUseCases
{
    Task<CompanyDto> GetMyCompanyAsync(Guid userId, string email, CancellationToken cancellationToken);
    Task<CompanyDto> UpdateMyCompanyAsync(Guid userId, string email, UpdateCompanyProfileRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<InternshipDto>> ListMyInternshipsAsync(Guid userId, string email, CancellationToken cancellationToken);
    Task<InternshipDto> CreateInternshipAsync(Guid userId, string email, SaveInternshipRequest request, CancellationToken cancellationToken);
    Task<InternshipDto> SaveInternshipAsync(Guid userId, string email, string internshipId, SaveInternshipRequest request, CancellationToken cancellationToken);
    Task DeleteInternshipAsync(Guid userId, string email, string internshipId, CancellationToken cancellationToken);
    Task<IReadOnlyList<CompanyApplicationDto>> ListApplicationsAsync(Guid userId, string email, CancellationToken cancellationToken);
    Task<CompanyApplicationDto> DecideApplicationAsync(Guid userId, string email, string applicationId, DecideApplicationRequest request, CancellationToken cancellationToken);
}
