using InternUp.Application.Companies;
using InternUp.Application.Universities.Dtos;
using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface IStudentApplicationRepository
{
    Task<IReadOnlyList<CompanyApplicationView>> GetForCompanyAsync(string companyId, CancellationToken cancellationToken);
    Task<CompanyApplicationView?> FindViewAsync(string id, CancellationToken cancellationToken);
    Task<StudentApplication?> FindAsync(string id, CancellationToken cancellationToken);
    Task<int> CountAcceptedAsync(string internshipId, CancellationToken cancellationToken);
    Task<IReadOnlyList<UniversityStudentApplicationDto>> GetForUniversityAsync(string universityId, CancellationToken cancellationToken);
}
