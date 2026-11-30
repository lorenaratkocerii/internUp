using System.Text.Json;
using InternUp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InternUp.Infrastructure.Persistence.Seed;

internal sealed class CompanyDetailsSeeder(InternUpDbContext context, ILogger<CompanyDetailsSeeder> logger)
{
    private const string ResourceName = "InternUp.Infrastructure.Persistence.Seed.company-details-seed.json";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await using var stream = typeof(CompanyDetailsSeeder).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Mungon resursi {ResourceName}.");
        var seed = await JsonSerializer.DeserializeAsync<DetailsSeed>(stream, JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Seed-i i detajeve të kompanive është bosh.");

        var companyIds = seed.Companies.Select(company => company.Id).ToList();
        var companies = await context.Companies
            .Include(company => company.Technologies)
            .Include(company => company.Benefits)
            .AsSplitQuery()
            .Where(company => companyIds.Contains(company.Id) && company.OwnerUserId == null && company.Description == "")
            .ToDictionaryAsync(company => company.Id, cancellationToken);
        foreach (var details in seed.Companies.Where(details => companies.ContainsKey(details.Id)))
        {
            companies[details.Id].UpdateDetails(
                details.Description,
                details.History,
                details.FoundedYear,
                details.Website,
                details.Size,
                WorkModeExtensions.Parse(details.WorkMode),
                details.Culture,
                details.CoverImage,
                details.CoverAlt,
                details.CoverPosition,
                details.Technologies,
                details.Benefits);
        }

        var internshipIds = seed.Internships
            .Where(internship => internship.Responsibilities.Count + internship.Requirements.Count > 0)
            .Select(internship => internship.Id)
            .ToList();
        var internships = await context.Internships
            .Include(internship => internship.Skills.OrderBy(skill => skill.Id))
            .Include(internship => internship.Responsibilities)
            .Include(internship => internship.Requirements)
            .AsSplitQuery()
            .Where(internship => internshipIds.Contains(internship.Id)
                && !internship.Responsibilities.Any()
                && !internship.Requirements.Any())
            .ToDictionaryAsync(internship => internship.Id, cancellationToken);
        foreach (var details in seed.Internships.Where(details => internships.ContainsKey(details.Id)))
        {
            var internship = internships[details.Id];
            internship.ReplaceDetails(internship.Skills.Select(skill => skill.Name).ToList(), details.Responsibilities, details.Requirements);
        }

        if (companies.Count == 0 && internships.Count == 0) return;
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Seed-i i detajeve plotësoi {Companies} kompani dhe {Internships} praktika.",
            companies.Count,
            internships.Count);
    }

    private sealed record DetailsSeed(List<CompanyDetailsSeed> Companies, List<InternshipDetailsSeed> Internships);

    private sealed record CompanyDetailsSeed(
        string Id,
        string Description,
        string History,
        int FoundedYear,
        string Website,
        string Size,
        string WorkMode,
        string Culture,
        string CoverImage,
        string CoverAlt,
        string CoverPosition,
        List<string> Technologies,
        List<string> Benefits);

    private sealed record InternshipDetailsSeed(string Id, List<string> Responsibilities, List<string> Requirements);
}
