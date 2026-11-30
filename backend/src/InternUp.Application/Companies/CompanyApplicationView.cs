using InternUp.Domain.Entities;

namespace InternUp.Application.Companies;

public sealed record CompanyApplicationView(
    StudentApplication Application,
    string CompanyId,
    string CompanyName,
    string PositionTitle,
    string StudentEmail,
    string StudentName,
    string University,
    string Major,
    string City,
    IReadOnlyList<string> Skills,
    string? VerifiedBy);
