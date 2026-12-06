using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfFaqRepository(InternUpDbContext context) : IFaqRepository
{
    public async Task<IReadOnlyList<FaqItem>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        var query = context.FaqItems.AsNoTracking();
        if (activeOnly) query = query.Where(item => item.IsActive);
        return await query.OrderBy(item => item.DisplayOrder).ThenBy(item => item.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<FaqItem?> FindForUpdateAsync(string id, CancellationToken cancellationToken) =>
        context.FaqItems.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string id, CancellationToken cancellationToken) =>
        context.FaqItems.AnyAsync(item => item.Id == id, cancellationToken);

    public Task<bool> QuestionExistsAsync(string question, string? exceptId, CancellationToken cancellationToken) =>
        context.FaqItems.AnyAsync(item => item.Question == question && item.Id != exceptId, cancellationToken);

    public async Task<int> GetNextDisplayOrderAsync(CancellationToken cancellationToken) =>
        (await context.FaqItems.Select(item => (int?)item.DisplayOrder).MaxAsync(cancellationToken) ?? 0) + 1;

    public void Add(FaqItem item) => context.FaqItems.Add(item);
}
