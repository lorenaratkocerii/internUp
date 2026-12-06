using InternUp.Application.Exceptions;
using InternUp.Application.Faq.Dtos;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Ports.Outbound;
using InternUp.Domain.Entities;
using InternUp.Domain.Exceptions;

namespace InternUp.Application.Faq;

public sealed class FaqService(IFaqRepository faq, IUnitOfWork unitOfWork, TimeProvider timeProvider) : IFaqUseCases
{
    private const int QuestionMaxLength = 300;
    private const int AnswerMaxLength = 2000;

    public async Task<IReadOnlyList<FaqItemDto>> ListAsync(CancellationToken cancellationToken) =>
        (await faq.GetAllAsync(activeOnly: true, cancellationToken))
            .Select(item => new FaqItemDto(item.Id, item.Question, item.Answer))
            .ToList();

    public async Task<IReadOnlyList<AdminFaqItemDto>> GetAllForAdminAsync(CancellationToken cancellationToken) =>
        (await faq.GetAllAsync(activeOnly: false, cancellationToken)).Select(ToAdminDto).ToList();

    public async Task<AdminFaqItemDto> CreateAsync(SaveFaqItemRequest request, CancellationToken cancellationToken)
    {
        var id = RequireId(request.Id);
        if (await faq.ExistsAsync(id, cancellationToken)) throw new ConflictException($"Pyetja '{id}' ekziston tashmë.");
        var question = Required(request.Question, QuestionMaxLength, "Pyetja");
        if (await faq.QuestionExistsAsync(question, null, cancellationToken)) throw new ConflictException("Kjo pyetje ekziston tashmë.");
        if (request.DisplayOrder < 0) throw new DomainException("Renditja nuk mund të jetë negative.");

        var item = new FaqItem
        {
            Id = id,
            Question = question,
            Answer = Required(request.Answer, AnswerMaxLength, "Përgjigjja"),
            DisplayOrder = request.DisplayOrder ?? await faq.GetNextDisplayOrderAsync(cancellationToken),
            IsActive = request.IsActive,
            CreatedAt = timeProvider.GetUtcNow(),
        };
        faq.Add(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToAdminDto(item);
    }

    public async Task<AdminFaqItemDto> UpdateAsync(string id, SaveFaqItemRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Id) && !string.Equals(request.Id.Trim(), id, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("ID në trup nuk përputhet me ID-në në adresë.");
        var item = await FindOrThrowAsync(id, cancellationToken);
        var question = Required(request.Question, QuestionMaxLength, "Pyetja");
        if (await faq.QuestionExistsAsync(question, item.Id, cancellationToken)) throw new ConflictException("Kjo pyetje ekziston tashmë.");
        if (request.DisplayOrder < 0) throw new DomainException("Renditja nuk mund të jetë negative.");

        item.Question = question;
        item.Answer = Required(request.Answer, AnswerMaxLength, "Përgjigjja");
        item.DisplayOrder = request.DisplayOrder ?? item.DisplayOrder;
        item.IsActive = request.IsActive;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToAdminDto(item);
    }

    public async Task<AdminFaqItemDto> DeactivateAsync(string id, CancellationToken cancellationToken)
    {
        var item = await FindOrThrowAsync(id, cancellationToken);
        item.IsActive = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToAdminDto(item);
    }

    private async Task<FaqItem> FindOrThrowAsync(string id, CancellationToken cancellationToken) =>
        await faq.FindForUpdateAsync(id.Trim().ToLowerInvariant(), cancellationToken)
            ?? throw new NotFoundException($"Pyetja '{id}' nuk u gjet.");

    private static string RequireId(string? value)
    {
        var id = value?.Trim().ToLowerInvariant() ?? "";
        if (id.Length is < 2 or > 100 || id.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '-'))
            throw new DomainException("ID-ja duhet të ketë 2-100 shkronja, numra ose viza.");
        return id;
    }

    private static string Required(string? value, int maxLength, string label)
    {
        var normalized = value?.Trim() ?? "";
        if (normalized.Length == 0 || normalized.Length > maxLength) throw new DomainException($"Fusha {label} duhet të ketë 1-{maxLength} karaktere.");
        return normalized;
    }

    private static AdminFaqItemDto ToAdminDto(FaqItem item) =>
        new(item.Id, item.Question, item.Answer, item.DisplayOrder, item.IsActive, item.CreatedAt);
}
