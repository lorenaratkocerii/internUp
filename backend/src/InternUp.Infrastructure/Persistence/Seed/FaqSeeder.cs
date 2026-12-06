using System.Text.Json;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InternUp.Infrastructure.Persistence.Seed;

internal sealed class FaqSeeder(InternUpDbContext context, ILogger<FaqSeeder> logger)
{
    private const string ResourceName = "InternUp.Infrastructure.Persistence.Seed.faq-seed.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await context.FaqItems.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Tabela e pyetjeve të shpeshta ka të dhëna; seed-i i FAQ u anashkalua.");
            return;
        }

        await using var stream = typeof(FaqSeeder).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Skedari i seed-it '{ResourceName}' nuk u gjet.");
        var items = await JsonSerializer.DeserializeAsync<List<FaqSeed>>(stream, JsonOptions, cancellationToken) ?? [];
        var now = DateTimeOffset.UtcNow;

        context.FaqItems.AddRange(items.Select((item, index) => new FaqItem
        {
            Id = item.Id,
            Question = item.Question,
            Answer = item.Answer,
            DisplayOrder = index + 1,
            IsActive = true,
            CreatedAt = now,
        }));

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seed-i i FAQ përfundoi: {Items} pyetje.", items.Count);
    }

    private sealed record FaqSeed(string Id, string Question, string Answer);
}
