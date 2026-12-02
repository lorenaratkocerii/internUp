using InternUp.Domain.Entities;

namespace InternUp.Application.Ports.Outbound;

public interface IContactMessageRepository
{
    Task<IReadOnlyList<ContactMessage>> GetAllAsync(bool unreadOnly, CancellationToken cancellationToken);
    Task<ContactMessage?> FindAsync(string id, CancellationToken cancellationToken);
    void Add(ContactMessage message);
    void Remove(ContactMessage message);
}
