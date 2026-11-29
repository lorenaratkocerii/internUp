namespace InternUp.Domain.Entities;

public sealed class StudentInternshipProgress
{
    public Guid UserId { get; set; }
    public string InternshipTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public int DurationWeeks { get; set; }
    public int CurrentWeek { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
