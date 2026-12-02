using InternUp.Application.Contact.Dtos;
using InternUp.Application.Exceptions;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;

namespace InternUp.Application.Contact;

public sealed class ContactService(IContactMessageRepository messages, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IContactUseCases
{
    public async Task<ContactMessageDto> SendAsync(SendContactMessageRequest request, CancellationToken cancellationToken)
    {
        var message = ContactMessage.Create(
            Guid.NewGuid().ToString("N"),
            request.Name,
            request.Email,
            request.Audience,
            request.Subject,
            request.Message,
            timeProvider.GetUtcNow());

        messages.Add(message);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(message);
    }

    public async Task<IReadOnlyList<ContactMessageDto>> GetAllAsync(bool unreadOnly, CancellationToken cancellationToken) =>
        (await messages.GetAllAsync(unreadOnly, cancellationToken)).Select(ToDto).ToList();

    public async Task<ContactMessageDto> MarkAsReadAsync(string id, CancellationToken cancellationToken)
    {
        var message = await messages.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Mesazhi '{id}' nuk u gjet.");
        message.MarkAsRead();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(message);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var message = await messages.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Mesazhi '{id}' nuk u gjet.");
        messages.Remove(message);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static ContactMessageDto ToDto(ContactMessage message) => new(message.Id, message.Name, message.Email,
        message.Audience, message.Subject, message.Message, message.IsRead, message.CreatedAt);
}
