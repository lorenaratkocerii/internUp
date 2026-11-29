using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfStoryCategoryRepository(InternUpDbContext context) : IStoryCategoryRepository
{
    public async Task<IReadOnlyList<StoryCategory>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        var query = context.StoryCategories.AsNoTracking();
        if (activeOnly) query = query.Where(category => category.IsActive);
        return await query.OrderBy(category => category.DisplayOrder).ThenBy(category => category.Title).ToListAsync(cancellationToken);
    }

    public Task<StoryCategory?> FindAsync(string id, CancellationToken cancellationToken) =>
        context.StoryCategories.FirstOrDefaultAsync(category => category.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
        context.StoryCategories.AnyAsync(category => category.Id == id, cancellationToken);

    public async Task<int> GetNextDisplayOrderAsync(CancellationToken cancellationToken) =>
        (await context.StoryCategories.Select(category => (int?)category.DisplayOrder).MaxAsync(cancellationToken) ?? 0) + 1;

    public void Add(StoryCategory category) => context.StoryCategories.Add(category);
}
