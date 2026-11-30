using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfCompanyAccountRepository(InternUpDbContext context) : ICompanyAccountRepository
{
    public Task<CompanyProfile?> FindProfileAsync(Guid userId, CancellationToken cancellationToken) =>
        context.CompanyProfiles.AsNoTracking().FirstOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);
}
