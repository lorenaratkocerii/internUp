using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfCareerFieldRepository(InternUpDbContext context) : ICareerFieldRepository
{
    public async Task<IReadOnlyList<CareerField>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        var query = context.CareerFields.AsNoTracking();
        if (activeOnly) query = query.Where(field => field.IsActive);
        return await query.OrderBy(field => field.DisplayOrder).ThenBy(field => field.Name).ToListAsync(cancellationToken);
    }

    public Task<CareerField?> FindAsync(string id, CancellationToken cancellationToken) =>
        context.CareerFields.AsNoTracking().FirstOrDefaultAsync(field => field.Id == id, cancellationToken);

    public Task<CareerField?> FindForUpdateAsync(string id, CancellationToken cancellationToken) =>
        context.CareerFields.FirstOrDefaultAsync(field => field.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
        context.CareerFields.AnyAsync(field => field.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, string? exceptId, CancellationToken cancellationToken) =>
        context.CareerFields.AnyAsync(field => field.Name == name && field.Id != exceptId, cancellationToken);

    public async Task<int> GetNextDisplayOrderAsync(CancellationToken cancellationToken) =>
        (await context.CareerFields.Select(field => (int?)field.DisplayOrder).MaxAsync(cancellationToken) ?? 0) + 1;

    public async Task<IReadOnlyList<BlogStory>> GetLatestStoriesAsync(string fieldName, int limit, CancellationToken cancellationToken) =>
        await context.BlogStories.AsNoTracking()
            .Include(story => story.Category)
            .Where(story => story.Field == fieldName)
            .OrderByDescending(story => story.PublishedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BlogStory>> GetStoriesForUpdateAsync(string fieldName, CancellationToken cancellationToken) =>
        await context.BlogStories.Where(story => story.Field == fieldName).ToListAsync(cancellationToken);

    public void Add(CareerField field) => context.CareerFields.Add(field);
}
