using System.Text.Json;
using InternUp.Application.Companies;
using InternUp.Application.Ports.Outbound;
using InternUp.Application.Universities.Dtos;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence.Repositories;

internal sealed class EfStudentApplicationRepository(InternUpDbContext context) : IStudentApplicationRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<IReadOnlyList<CompanyApplicationView>> GetForCompanyAsync(string companyId, CancellationToken cancellationToken) =>
        LoadViewsAsync(Rows().Where(row => row.CompanyId == companyId), cancellationToken);

    public async Task<CompanyApplicationView?> FindViewAsync(string id, CancellationToken cancellationToken) =>
        (await LoadViewsAsync(Rows().Where(row => row.Application.Id == id), cancellationToken)).FirstOrDefault();

    public Task<StudentApplication?> FindAsync(string id, CancellationToken cancellationToken) =>
        context.StudentApplications.FirstOrDefaultAsync(application => application.Id == id, cancellationToken);

    public Task<int> CountAcceptedAsync(string internshipId, CancellationToken cancellationToken) =>
        context.StudentApplications.CountAsync(application =>
            application.InternshipId == internshipId && application.Status == CandidateStatus.Accepted, cancellationToken);

    public async Task<IReadOnlyList<UniversityStudentApplicationDto>> GetForUniversityAsync(string universityId, CancellationToken cancellationToken)
    {
        var studentEmails = context.Set<StudentVerification>().AsNoTracking()
            .Where(verification => verification.UniversityId == universityId)
            .Select(verification => verification.StudentEmail);
        return await (from application in context.StudentApplications.AsNoTracking()
            join user in context.Users.AsNoTracking() on application.StudentUserId equals user.Id
            where studentEmails.Contains(user.Email)
            select new UniversityStudentApplicationDto(application.Id, user.Email, application.Status))
            .ToListAsync(cancellationToken);
    }

    private IQueryable<ApplicationRow> Rows() =>
        from application in context.StudentApplications.AsNoTracking()
        join internship in context.Internships.AsNoTracking() on application.InternshipId equals internship.Id
        select new ApplicationRow
        {
            Application = application,
            CompanyId = internship.CompanyId,
            CompanyName = internship.Company.Name,
            PositionTitle = internship.Title,
        };

    private async Task<IReadOnlyList<CompanyApplicationView>> LoadViewsAsync(IQueryable<ApplicationRow> query, CancellationToken cancellationToken)
    {
        var rows = await query.OrderByDescending(row => row.Application.SubmittedAt).ToListAsync(cancellationToken);
        if (rows.Count == 0) return [];

        var userIds = rows.Select(row => row.Application.StudentUserId).Distinct().ToList();
        var profiles = await context.StudentProfiles.AsNoTracking()
            .Where(profile => userIds.Contains(profile.UserId))
            .ToDictionaryAsync(profile => profile.UserId, cancellationToken);
        var emails = await context.Users.AsNoTracking()
            .Where(user => userIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => user.Email, cancellationToken);

        var emailList = emails.Values.Distinct().ToList();
        var verifications = await context.Set<StudentVerification>().AsNoTracking()
            .Where(verification => emailList.Contains(verification.StudentEmail))
            .ToListAsync(cancellationToken);
        var latest = verifications
            .GroupBy(verification => verification.StudentEmail)
            .ToDictionary(group => group.Key, group => group
                .OrderByDescending(verification => verification.SubmittedAt)
                .ThenBy(verification => verification.Id)
                .First());
        var universityIds = latest.Values.Select(verification => verification.UniversityId).Distinct().ToList();
        var universityNames = await context.Set<University>().AsNoTracking()
            .Where(university => universityIds.Contains(university.Id))
            .ToDictionaryAsync(university => university.Id, university => university.ShortName, cancellationToken);

        var views = new List<CompanyApplicationView>(rows.Count);
        foreach (var row in rows)
        {
            if (!profiles.TryGetValue(row.Application.StudentUserId, out var profile)
                || !emails.TryGetValue(row.Application.StudentUserId, out var email))
            {
                continue;
            }

            using var details = ReadDetails(profile.DetailsJson);
            var name = string.Join(" ", new[]
            {
                Read(details, "firstName", profile.FirstName),
                Read(details, "lastName", profile.LastName),
            }.Where(value => !string.IsNullOrWhiteSpace(value)));
            var verifiedBy = latest.TryGetValue(email, out var verification) && verification.Status == VerificationStatus.Verified
                ? universityNames.GetValueOrDefault(verification.UniversityId, string.Empty)
                : null;

            views.Add(new CompanyApplicationView(
                row.Application,
                row.CompanyId,
                row.CompanyName,
                row.PositionTitle,
                email,
                string.IsNullOrWhiteSpace(name) ? "Student/e" : name,
                profile.University,
                profile.StudyProgram,
                profile.City,
                Read(details, "technicalSkills", new List<string>()),
                verifiedBy));
        }
        return views;
    }

    private static JsonDocument ReadDetails(string? json)
    {
        try { return JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json); }
        catch (JsonException) { return JsonDocument.Parse("{}"); }
    }

    private static T Read<T>(JsonDocument details, string key, T fallback)
    {
        if (details.RootElement.ValueKind != JsonValueKind.Object || !details.RootElement.TryGetProperty(key, out var value)) return fallback;
        try { return value.ValueKind == JsonValueKind.Null ? fallback : value.Deserialize<T>(JsonOptions) ?? fallback; }
        catch (JsonException) { return fallback; }
    }

    private sealed class ApplicationRow
    {
        public required StudentApplication Application { get; init; }
        public required string CompanyId { get; init; }
        public required string CompanyName { get; init; }
        public required string PositionTitle { get; init; }
    }
}
