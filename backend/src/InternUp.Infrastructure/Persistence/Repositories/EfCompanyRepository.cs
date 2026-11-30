using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfCompanyRepository(InternUpDbContext context) : ICompanyRepository
{
    private IQueryable<Company> Detailed() =>
        context.Companies
            .Include(company => company.Technologies.OrderBy(technology => technology.Id))
            .Include(company => company.Benefits.OrderBy(benefit => benefit.Id))
            .AsSplitQuery();

    public async Task<IReadOnlyList<Company>> GetAllAsync(CancellationToken cancellationToken) =>
        await Detailed()
            .AsNoTracking()
            .OrderBy(company => company.DisplayOrder)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Company>> GetPartnersAsync(CancellationToken cancellationToken) =>
        await context.Companies
            .AsNoTracking()
            .Where(company => company.IsPartner)
            .OrderBy(company => company.DisplayOrder)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        context.Companies.CountAsync(cancellationToken);

    public Task<Company?> FindAsync(string id, CancellationToken cancellationToken) =>
        Detailed().FirstOrDefaultAsync(company => company.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
        context.Companies.AnyAsync(company => company.Id == id, cancellationToken);

    public Task<Company?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        Detailed().FirstOrDefaultAsync(company => company.OwnerUserId == ownerUserId, cancellationToken);

    public void Add(Company company) => context.Companies.Add(company);

    public void Remove(Company company) => context.Companies.Remove(company);
}
