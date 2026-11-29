using InternUp.Domain.Entities;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/blog")]
[Produces("application/json")]
public sealed class AdminBlogController(InternUpDbContext db) : ControllerBase
{
    [HttpGet("stories")]
    public async Task<ActionResult<IReadOnlyList<AdminStoryDto>>> Stories(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var stories = await db.BlogStories.AsNoTracking().Include(story => story.Category).OrderByDescending(story => story.PublishedAt).ToListAsync(cancellationToken);
        return Ok(stories.Select(ToAdminDto).ToList());
    }

    [HttpPost("stories")]
    public async Task<ActionResult<AdminStoryDto>> CreateStory(AdminStoryRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var error = Validate(request);
        if (error is not null) return BadRequest(new { title = error });
        if (!await db.StoryCategories.AnyAsync(category => category.Id == request.Category && category.IsActive, cancellationToken)) return BadRequest(new { title = "Zgjidh një kategori aktive." });
        if (await db.BlogStories.AnyAsync(item => item.Id == request.Id.Trim(), cancellationToken)) return Conflict(new { title = "ID e historisë ekziston." });
        var company = await FindCompany(request.CompanyId, cancellationToken);
        if (company is null) return BadRequest(new { title = "Zgjidh një kompani ekzistuese." });
        var story = new BlogStory { Id = request.Id.Trim(), PublishedAt = DateTimeOffset.UtcNow };
        Apply(story, request, company);
        db.BlogStories.Add(story);
        await db.SaveChangesAsync(cancellationToken);
        return Created($"/api/admin/blog/stories/{story.Id}", ToAdminDto(story));
    }

    [HttpPut("stories/{id}")]
    public async Task<ActionResult<AdminStoryDto>> UpdateStory(string id, AdminStoryRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var story = await db.BlogStories.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (story is null) return NotFound();
        if (!string.Equals(request.Id?.Trim(), id, StringComparison.Ordinal)) return BadRequest(new { title = "ID nuk mund të ndryshohet gjatë editimit." });
        var error = Validate(request, creating: false);
        if (error is not null) return BadRequest(new { title = error });
        if (!await db.StoryCategories.AnyAsync(category => category.Id == request.Category && category.IsActive, cancellationToken)) return BadRequest(new { title = "Zgjidh një kategori aktive." });
        var company = await FindCompany(request.CompanyId, cancellationToken);
        if (company is null) return BadRequest(new { title = "Zgjidh një kompani ekzistuese." });
        Apply(story, request, company);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToAdminDto(story));
    }

    [HttpDelete("stories/{id}")]
    public async Task<IActionResult> DeleteStory(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var story = await db.BlogStories.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (story is null) return NotFound();
        db.BlogStories.Remove(story);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    public sealed record AdminStoryDto(string Id, string Title, string Category, string AuthorName, string AuthorEmail,
        string CompanyName, DateTimeOffset PublishedAt, bool Verified, bool Featured, int ViewCount,
        string Excerpt, string Content, string Field, string CoverImage, string CoverAlt, string AuthorUniversity,
        string AuthorStudyProgram, bool Anonymous, string? CompanyId, string Position, int DurationMonths,
        string WorkMode, string Location, string Challenges, string Skills);

    public sealed record AdminStoryRequest(string Id, string Title, string Category, string Excerpt, string Content,
        string Field, string CoverImage, string CoverAlt, string AuthorName, string AuthorEmail, string AuthorUniversity,
        string AuthorStudyProgram, bool Anonymous, string? CompanyId, string Position, int DurationMonths,
        string WorkMode, string Location, string Challenges, string Skills, bool Verified, bool Featured);

    private async Task<Company?> FindCompany(string? id, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(id) ? null : await db.Companies.AsNoTracking().SingleOrDefaultAsync(company => company.Id == id, cancellationToken);

    private static string? Validate(AdminStoryRequest request, bool creating = true)
    {
        if (string.IsNullOrWhiteSpace(request.Id) || request.Id.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length is < 10 or > 110 ||
            string.IsNullOrWhiteSpace(request.Excerpt) || request.Excerpt.Trim().Length is < 30 or > 220 ||
            string.IsNullOrWhiteSpace(request.Content) || request.Content.Trim().Length < 300 || (request.Content?.Length ?? 0) > 20000 ||
            string.IsNullOrWhiteSpace(request.Category) || string.IsNullOrWhiteSpace(request.Field) ||
            string.IsNullOrWhiteSpace(request.Position) || request.Position.Trim().Length > 200 ||
            request.DurationMonths is < 1 or > 24 || string.IsNullOrWhiteSpace(request.WorkMode) ||
            string.IsNullOrWhiteSpace(request.Location) || request.Location.Trim().Length > 150 ||
            (request.CoverAlt?.Length ?? 0) > 300 || (request.AuthorName?.Length ?? 0) > 150 ||
            (request.AuthorEmail?.Length ?? 0) > 254 || (request.AuthorUniversity?.Length ?? 0) > 200 ||
            (request.AuthorStudyProgram?.Length ?? 0) > 150 || (request.CoverImage?.Length ?? 0) > 2000000 ||
            (request.Challenges?.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length ?? 0) > 8 ||
            (request.Skills?.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length ?? 0) > 8)
            return "Plotëso fushat e kërkuara dhe kontrollo kufijtë e karaktereve.";
        return null;
    }

    private static void Apply(BlogStory story, AdminStoryRequest request, Company company)
    {
        static List<string> Lines(string value) => value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(item => item.TrimEnd('\r')).Where(item => item.Length > 0).ToList();
        story.Title = request.Title.Trim();
        story.CategoryId = request.Category.Trim();
        story.Excerpt = request.Excerpt.Trim();
        story.ContentJson = System.Text.Json.JsonSerializer.Serialize(Lines(request.Content));
        story.Field = request.Field.Trim();
        story.CoverImage = request.CoverImage?.Trim() ?? "";
        story.CoverAlt = request.CoverAlt?.Trim() ?? "";
        story.AuthorName = request.Anonymous ? "" : request.AuthorName?.Trim() ?? "";
        story.AuthorEmail = request.AuthorEmail?.Trim() ?? "";
        story.AuthorUniversity = request.AuthorUniversity?.Trim() ?? "";
        story.AuthorStudyProgram = request.AuthorStudyProgram?.Trim() ?? "";
        story.Anonymous = request.Anonymous;
        story.CompanyId = company.Id;
        story.CompanyName = company.Name;
        story.Position = request.Position.Trim();
        story.DurationMonths = request.DurationMonths;
        story.WorkMode = request.WorkMode.Trim();
        story.Location = request.Location.Trim();
        story.ChallengesJson = System.Text.Json.JsonSerializer.Serialize(Lines(request.Challenges));
        story.SkillsJson = System.Text.Json.JsonSerializer.Serialize(Lines(request.Skills));
        story.Verified = request.Verified;
        story.VerifiedAt = request.Verified ? story.VerifiedAt ?? DateTimeOffset.UtcNow : null;
        story.Featured = request.Featured;
    }

    private static AdminStoryDto ToAdminDto(BlogStory story)
    {
        static List<string> Read(string value) => System.Text.Json.JsonSerializer.Deserialize<List<string>>(value) ?? [];
        return new AdminStoryDto(story.Id, story.Title, story.CategoryId, story.AuthorName, story.AuthorEmail,
            story.CompanyName, story.PublishedAt, story.Verified, story.Featured, story.ViewCount, story.Excerpt,
            string.Join("\n\n", Read(story.ContentJson)), story.Field, story.CoverImage, story.CoverAlt,
            story.AuthorUniversity, story.AuthorStudyProgram, story.Anonymous, story.CompanyId, story.Position,
            story.DurationMonths, story.WorkMode, story.Location, string.Join("\n", Read(story.ChallengesJson)),
            string.Join("\n", Read(story.SkillsJson)));
    }
}
