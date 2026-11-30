using InternUp.Domain.Enums;
using InternUp.Domain.Exceptions;

namespace InternUp.Domain.Entities;

public sealed class StudentApplication
{
    public string Id { get; set; } = string.Empty;
    public Guid StudentUserId { get; set; }
    public string InternshipId { get; set; } = string.Empty;
    public string Cv { get; set; } = string.Empty;
    public string CoverLetter { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public DateTimeOffset SubmittedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public void ChangeStatus(string status, DateTimeOffset now)
    {
        if (!CandidateStatus.CanTransition(Status, status))
        {
            throw new DomainException("Ky ndryshim i statusit nuk lejohet.");
        }
        Status = status;
        UpdatedAt = now;
    }
}
