using InternUp.Application.Contact.Dtos;

namespace InternUp.Application.Ports.Inbound;

public interface IContactUseCases
{
    Task<ContactMessageDto> SendAsync(SendContactMessageRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<ContactMessageDto>> GetAllAsync(bool unreadOnly, CancellationToken cancellationToken);
    Task<ContactMessageDto> MarkAsReadAsync(string id, CancellationToken cancellationToken);
    Task DeleteAsync(string id, CancellationToken cancellationToken);
}
