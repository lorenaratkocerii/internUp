using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfContactMessageRepository(InternUpDbContext context) : IContactMessageRepository
{
    public async Task<IReadOnlyList<ContactMessage>> GetAllAsync(bool unreadOnly, CancellationToken cancellationToken)
    {
        var query = context.ContactMessages.AsNoTracking();
        if (unreadOnly) query = query.Where(message => !message.IsRead);
        return await query.OrderByDescending(message => message.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<ContactMessage?> FindAsync(string id, CancellationToken cancellationToken) =>
        context.ContactMessages.FirstOrDefaultAsync(message => message.Id == id, cancellationToken);

    public void Add(ContactMessage message) => context.ContactMessages.Add(message);

    public void Remove(ContactMessage message) => context.ContactMessages.Remove(message);
}
