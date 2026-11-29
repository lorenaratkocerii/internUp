using System.Text.Json;
using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InternUp.Infrastructure.Persistence.Seed;

internal sealed class BlogSeeder(InternUpDbContext context, ILogger<BlogSeeder> logger)
{
    private const string ResourceName = "InternUp.Infrastructure.Persistence.Seed.blog-seed.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await context.BlogStories.AnyAsync(cancellationToken)) return;
        await using var stream = typeof(BlogSeeder).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Skedari i seed-it '{ResourceName}' nuk u gjet.");
        var stories = await JsonSerializer.DeserializeAsync<List<BlogStorySeed>>(stream, JsonOptions, cancellationToken) ?? [];
        context.BlogStories.AddRange(stories.Select(story => new BlogStory
        {
            Id = story.Id, AuthorUserId = null, Title = story.Title, Excerpt = story.Excerpt,
            ContentJson = JsonSerializer.Serialize(story.Content), CategoryId = story.Category, Field = story.Field,
            CoverImage = story.CoverImage, CoverAlt = story.CoverAlt, AuthorName = story.Author.Name,
            AuthorUniversity = story.Author.University, AuthorStudyProgram = story.Author.StudyProgram ?? "",
            AuthorEmail = story.Author.Email ?? "", Anonymous = story.Anonymous, Verified = story.Verified,
            VerifiedAt = story.VerifiedAt, CompanyId = story.CompanyId, CompanyName = story.CompanyName,
            Position = story.Position, DurationMonths = story.DurationMonths, WorkMode = story.WorkMode,
            Location = story.Location, ChallengesJson = JsonSerializer.Serialize(story.Challenges),
            SkillsJson = JsonSerializer.Serialize(story.Skills), PublishedAt = story.PublishedAt, Featured = story.Featured,
        }));
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seed-i i blogut ruajti {Count} histori në databazë.", stories.Count);
    }

    private sealed record BlogStorySeed(string Id, string Title, string Excerpt, List<string> Content, string Category,
        string Field, string CoverImage, string CoverAlt, BlogAuthorSeed Author, bool Anonymous, bool Verified,
        DateTimeOffset? VerifiedAt, string? CompanyId, string CompanyName, string Position, int DurationMonths,
        string WorkMode, string Location, List<string> Challenges, List<string> Skills, DateTimeOffset PublishedAt,
        bool Featured);
    private sealed record BlogAuthorSeed(string Name, string University, string? StudyProgram, string? Email);
}
