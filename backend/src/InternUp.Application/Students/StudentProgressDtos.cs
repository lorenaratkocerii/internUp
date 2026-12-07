namespace InternUp.Application.Students;

public sealed record StudentProgressDto(
    string StudentName,
    string StudentStatus,
    int ApplicationCount,
    int ProgressPercentage,
    string CurrentStatus,
    IReadOnlyList<StudentProgressEventDto> Timeline);

public sealed record StudentProgressEventDto(
    string Id,
    string Title,
    string Status,
    DateTimeOffset? Date,
    string? Detail);

public sealed record StudentProgressSnapshot(
    string Email,
    DateTime CreatedAt,
    bool IsActive,
    string FirstName,
    string LastName,
    string Phone,
    string City,
    string Country,
    string University,
    string Faculty,
    string StudyProgram,
    string StudyYear,
    string GraduationYear,
    string Gpa,
    string Cv,
    string Transcript,
    string DetailsJson,
    string? VerificationStatus,
    DateTimeOffset? VerificationSubmittedAt,
    DateTimeOffset? VerificationDecidedAt,
    IReadOnlyList<StudentApplicationProgressSnapshot> Applications,
    DateOnly? InternshipStartDate,
    int? InternshipDurationWeeks,
    string? InternshipTitle,
    string? InternshipCompany);

public sealed record StudentApplicationProgressSnapshot(
    string Status,
    DateTimeOffset SubmittedAt,
    DateTimeOffset UpdatedAt);
