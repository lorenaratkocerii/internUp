using InternUp.Application.Companies.Dtos;
using InternUp.Domain.Enums;
using InternUp.Domain.Exceptions;

namespace InternUp.Application.Companies;

internal sealed record InternshipDraft(
    string Title,
    string Description,
    IReadOnlyList<string> Responsibilities,
    IReadOnlyList<string> Requirements,
    IReadOnlyList<string> Skills,
    string Location,
    WorkMode WorkMode,
    int DurationMonths,
    string Schedule,
    int Seats,
    bool Paid,
    decimal? Stipend,
    DateOnly OpensAt,
    DateOnly ClosesAt)
{
    public const string DefaultSchedule = "Orari caktohet me mentorin";

    public static InternshipDraft From(SaveInternshipRequest request)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        var description = request.Description?.Trim() ?? string.Empty;
        var responsibilities = Clean(request.Responsibilities);
        var requirements = Clean(request.Requirements);
        var skills = Clean(request.Skills);
        var location = request.Location?.Trim() ?? string.Empty;

        if (title.Length is < 5 or > 90) throw new DomainException("Titulli duhet të ketë 5–90 karaktere.");
        if (description.Length < 40) throw new DomainException("Përshkruaj pozitën me të paktën 40 karaktere.");
        if (requirements.Count == 0) throw new DomainException("Plotëso fushën \"Kërkesat\".");
        if (skills.Count == 0) throw new DomainException("Plotëso fushën \"Aftësitë e nevojshme\".");
        if (skills.Any(skill => skill.Length > 60)) throw new DomainException("Çdo aftësi duhet të ketë deri në 60 karaktere.");
        if (responsibilities.Concat(requirements).Any(item => item.Length > 500))
            throw new DomainException("Çdo përgjegjësi ose kërkesë duhet të ketë deri në 500 karaktere.");
        if (location.Length == 0) throw new DomainException("Plotëso fushën \"Lokacioni\".");
        if (location.Length > 100) throw new DomainException("Lokacioni duhet të ketë deri në 100 karaktere.");
        if (string.IsNullOrWhiteSpace(request.WorkMode)) throw new DomainException("Zgjidh Remote, Hybrid ose On-site.");
        var workMode = WorkModeExtensions.Parse(request.WorkMode.Trim());
        if (request.DurationMonths is not { } duration || duration is < 1 or > 24)
            throw new DomainException("Kohëzgjatja duhet të jetë 1–24 muaj.");
        if (request.Seats is not { } seats || seats is < 1 or > 50)
            throw new DomainException("Numri i vendeve duhet të jetë 1–50.");
        if (request.Paid && request.Stipend is <= 0)
            throw new DomainException("Shuma duhet të jetë numër pozitiv (p.sh. 300).");
        if (request.OpensAt is not { } opensAt) throw new DomainException("Plotëso fushën \"Data e hapjes\".");
        if (request.ClosesAt is not { } closesAt) throw new DomainException("Plotëso fushën \"Afati i aplikimit\".");
        if (closesAt < opensAt) throw new DomainException("Afati i aplikimit nuk mund të jetë para datës së hapjes.");

        var schedule = request.Schedule?.Trim();
        return new InternshipDraft(
            title,
            description,
            responsibilities,
            requirements,
            skills,
            location,
            workMode,
            duration,
            string.IsNullOrEmpty(schedule) ? DefaultSchedule : schedule,
            seats,
            request.Paid,
            request.Paid ? request.Stipend : null,
            opensAt,
            closesAt);
    }

    private static List<string> Clean(IReadOnlyList<string>? values) =>
        (values ?? [])
            .Select(value => value?.Trim() ?? string.Empty)
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
