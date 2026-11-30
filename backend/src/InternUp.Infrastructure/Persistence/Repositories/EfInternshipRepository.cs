using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfInternshipRepository(InternUpDbContext context) : IInternshipRepository
{
    private IQueryable<Internship> Detailed() =>
        context.Internships
            .Include(internship => internship.Company)
            .Include(internship => internship.Skills.OrderBy(skill => skill.Id))
            .Include(internship => internship.Responsibilities.OrderBy(responsibility => responsibility.Id))
            .Include(internship => internship.Requirements.OrderBy(requirement => requirement.Id))
            .AsSplitQuery();

    private IQueryable<Internship> Query() =>
        Detailed()
            .AsNoTracking()
            .OrderBy(internship => internship.DisplayOrder);

    public async Task<IReadOnlyList<Internship>> GetAllAsync(CancellationToken cancellationToken) =>
        await Query().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Internship>> GetFeaturedAsync(CancellationToken cancellationToken) =>
        await Query().Where(internship => internship.Featured).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> GetTitlesAsync(CancellationToken cancellationToken) =>
        await context.Internships.AsNoTracking().Select(internship => internship.Title).ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) =>
        context.Internships.CountAsync(cancellationToken);

    public Task<Internship?> FindAsync(string id, CancellationToken cancellationToken) =>
        context.Internships.FirstOrDefaultAsync(internship => internship.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
        context.Internships.AnyAsync(internship => internship.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Internship>> GetByCompanyAsync(string companyId, CancellationToken cancellationToken) =>
        await Query().Where(internship => internship.CompanyId == companyId).ToListAsync(cancellationToken);

    public Task<Internship?> FindDetailedAsync(string id, CancellationToken cancellationToken) =>
        Detailed().FirstOrDefaultAsync(internship => internship.Id == id, cancellationToken);

    public async Task<int> GetFirstDisplayOrderAsync(CancellationToken cancellationToken) =>
        await context.Internships.MinAsync(internship => (int?)internship.DisplayOrder, cancellationToken) ?? 1;

    public void Add(Internship internship) => context.Internships.Add(internship);

    public void Remove(Internship internship) => context.Internships.Remove(internship);
}
