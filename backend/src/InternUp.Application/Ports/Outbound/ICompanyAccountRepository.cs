using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface ICompanyAccountRepository
{
    Task<CompanyProfile?> FindProfileAsync(Guid userId, CancellationToken cancellationToken);
}
