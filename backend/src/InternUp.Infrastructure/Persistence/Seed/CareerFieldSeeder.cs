using System.Text.Json;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InternUp.Infrastructure.Persistence.Seed;

internal sealed class CareerFieldSeeder(InternUpDbContext context, ILogger<CareerFieldSeeder> logger)
{
    private const string ResourceName = "InternUp.Infrastructure.Persistence.Seed.career-field-seed.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static readonly JsonSerializerOptions WriteOptions = new(JsonSerializerDefaults.Web);

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await context.CareerFields.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Tabela e fushave ka të dhëna; seed-i i fushave u anashkalua.");
            return;
        }

        await using var stream = typeof(CareerFieldSeeder).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Skedari i seed-it '{ResourceName}' nuk u gjet.");
        var fields = await JsonSerializer.DeserializeAsync<List<CareerFieldSeed>>(stream, JsonOptions, cancellationToken) ?? [];
        var now = DateTimeOffset.UtcNow;

        context.CareerFields.AddRange(fields.Select((field, index) => new CareerField
        {
            Id = field.Id,
            Name = field.Name,
            Tagline = field.Tagline,
            Description = field.Description,
            Image = field.Image,
            IndustriesJson = JsonSerializer.Serialize(field.Industries, WriteOptions),
            RolesJson = JsonSerializer.Serialize(field.Roles, WriteOptions),
            SkillsJson = JsonSerializer.Serialize(field.Skills, WriteOptions),
            RoadmapJson = JsonSerializer.Serialize(field.Roadmap, WriteOptions),
            DisplayOrder = index + 1,
            IsActive = true,
            CreatedAt = now,
        }));

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seed-i i fushave përfundoi: {Fields} fusha.", fields.Count);
    }

    private sealed record CareerFieldSeed(string Id, string Name, string Tagline, string Description, string Image,
        List<string> Industries, List<string> Roles, List<string> Skills, List<RoadmapStepSeed> Roadmap);

    private sealed record RoadmapStepSeed(string Title, string Text);
}
