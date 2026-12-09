using System.Security.Claims;
using System.Text.Json;
using InternUp.Domain.Entities;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/blog/stories")]
[Produces("application/json")]
public sealed class BlogStoriesController(InternUpDbContext db, IMemoryCache cache) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [HttpGet("/api/blog/companies")]
    public async Task<ActionResult<IReadOnlyList<BlogCompanyDto>>> Companies(CancellationToken cancellationToken) =>
        Ok(await db.Companies.AsNoTracking().OrderBy(company => company.Name)
            .Select(company => new BlogCompanyDto(company.Id, company.Name, company.Location)).ToListAsync(cancellationToken));

    [HttpGet("/api/blog/companies/{id}")]
    public async Task<ActionResult<BlogCompanyDto>> Company(string id, CancellationToken cancellationToken)
    {
        var company = await db.Companies.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return company is null ? NotFound() : Ok(new BlogCompanyDto(company.Id, company.Name, company.Location));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BlogStoryDto>>> List(CancellationToken cancellationToken) =>
        Ok((await db.BlogStories.AsNoTracking().Include(story => story.Category).OrderByDescending(story => story.PublishedAt)
            .ToListAsync(cancellationToken)).Select(ToDto).ToList());

    [HttpGet("{id}")]
    public async Task<ActionResult<BlogStoryDto>> GetById(string id, CancellationToken cancellationToken)
    {
        var story = await db.BlogStories.AsNoTracking().Include(item => item.Category).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return story is null ? NotFound() : Ok(ToDto(story));
    }

    [HttpPost("{id}/view")]
    public async Task<IActionResult> RecordView(string id, CancellationToken cancellationToken)
    {
        var story = await db.BlogStories.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (story is null) return NotFound();
        var viewKey = $"story-view:{story.Id}:{HttpContext.Connection.RemoteIpAddress}";
        if (cache.TryGetValue(viewKey, out _)) return NoContent();
        story.ViewCount = checked(story.ViewCount + 1);
        await db.SaveChangesAsync(cancellationToken);
        cache.Set(viewKey, true, TimeSpan.FromHours(1));
        return NoContent();
    }

    [HttpGet("popular")]
    public async Task<ActionResult<IReadOnlyList<BlogStoryDto>>> Popular(CancellationToken cancellationToken) =>
        Ok((await db.BlogStories.AsNoTracking().Include(story => story.Category).OrderByDescending(story => story.Featured).ThenByDescending(story => story.ViewCount)
            .ThenByDescending(story => story.PublishedAt).Take(3).ToListAsync(cancellationToken)).Select(ToDto).ToList());

    [HttpPost]
    public async Task<ActionResult<BlogStoryDto>> Publish(PublishStoryRequest request, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated != true) return Unauthorized();
        if (!User.IsInRole("student")) return StatusCode(StatusCodes.Status403Forbidden);
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var authorId)) return Unauthorized();
        var student = await db.StudentProfiles.AsNoTracking().SingleOrDefaultAsync(profile => profile.UserId == authorId, cancellationToken);
        if (student is null) return StatusCode(StatusCodes.Status403Forbidden);
        if (!await db.StoryCategories.AnyAsync(category => category.Id == request.Category && category.IsActive, cancellationToken))
            return BadRequest(new { title = "Zgjidh një kategori aktive." });
        var company = await db.Companies.AsNoTracking().SingleOrDefaultAsync(item => item.Id == request.CompanyId, cancellationToken);
        if (company is null) return BadRequest(new { title = "Zgjidh kompani ekzistuese nga lista." });
        if (string.IsNullOrWhiteSpace(request.Id) || request.Id.Length > 100 ||
            request.Title.Trim().Length is < 10 or > 110 || request.Excerpt.Trim().Length is < 30 or > 220 ||
            request.Content.Sum(paragraph => paragraph.Length) < 300 || request.DurationMonths is < 1 or > 24 ||
            request.Challenges.Count > 8 || request.Skills.Count > 8 ||
            await db.BlogStories.AnyAsync(story => story.Id == request.Id, cancellationToken))
            return BadRequest(new { title = "Të dhënat e historisë nuk janë të vlefshme." });

        var story = new BlogStory
        {
            Id = request.Id.Trim(), AuthorUserId = authorId, Title = request.Title.Trim(), Excerpt = request.Excerpt.Trim(),
            ContentJson = JsonSerializer.Serialize(request.Content, JsonOptions), CategoryId = request.Category,
            Field = request.Field, CoverImage = request.CoverImage, CoverAlt = request.CoverAlt,
            AuthorName = request.Anonymous ? "" : User.FindFirstValue(ClaimTypes.Name) ?? request.Author?.Name ?? "",
            AuthorUniversity = student.University, AuthorStudyProgram = student.StudyProgram,
            AuthorEmail = User.FindFirstValue(ClaimTypes.Email) ?? "", Anonymous = request.Anonymous,
            CompanyId = company.Id, CompanyName = company.Name, Position = request.Position,
            DurationMonths = request.DurationMonths, WorkMode = request.WorkMode, Location = request.Location,
            ChallengesJson = JsonSerializer.Serialize(request.Challenges, JsonOptions),
            SkillsJson = JsonSerializer.Serialize(request.Skills, JsonOptions), PublishedAt = DateTimeOffset.UtcNow,
        };
        db.BlogStories.Add(story);
        await db.SaveChangesAsync(cancellationToken);
        story.Category = await db.StoryCategories.SingleAsync(category => category.Id == story.CategoryId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = story.Id }, ToDto(story));
    }

    [HttpPut("{id}/verification")]
    public async Task<ActionResult<BlogStoryDto>> SetVerification(string id, SetStoryVerificationRequest request, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated != true) return Unauthorized();
        if (!User.IsInRole("kompani")) return StatusCode(StatusCodes.Status403Forbidden);
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        var story = await db.BlogStories.Include(item => item.Category).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (story is null) return NotFound();
        var company = await db.CompanyProfiles.AsNoTracking().SingleOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);
        if (company is null || !string.Equals(company.CompanyName, story.CompanyName, StringComparison.OrdinalIgnoreCase)) return StatusCode(StatusCodes.Status403Forbidden);
        story.Verified = request.Verified;
        story.VerifiedAt = request.Verified ? DateTimeOffset.UtcNow : null;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(story));
    }

    private static BlogStoryDto ToDto(BlogStory story)
    {
        static IReadOnlyList<string> ReadList(string json) => JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? [];
        var author = story.Anonymous ? "Student anonim" : story.AuthorName;
        return new BlogStoryDto(story.Id, story.Title, story.Excerpt, ReadList(story.ContentJson), story.CategoryId, story.Category.Title, story.Field,
            story.CoverImage, story.CoverAlt,
            new BlogAuthorDto(author, story.Anonymous ? "?" : Initials(author), story.AuthorUniversity, story.AuthorStudyProgram, story.AuthorEmail),
            story.Anonymous, story.Verified, story.VerifiedAt, story.CompanyId, story.CompanyName, story.Position,
            story.DurationMonths, story.WorkMode, story.Location, ReadList(story.ChallengesJson), ReadList(story.SkillsJson), story.PublishedAt, story.Featured, story.ViewCount);
    }

    private static string Initials(string name) => string.Join("", name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => part[..1].ToUpperInvariant()));

    public sealed record PublishStoryRequest(string Id, string Title, string Excerpt, List<string> Content, string Category, string Field,
        string CoverImage, string CoverAlt, BlogAuthorDto? Author, bool Anonymous, string? CompanyId, string CompanyName, string Position,
        int DurationMonths, string WorkMode, string Location, List<string> Challenges, List<string> Skills, bool Featured = false);
    public sealed record BlogAuthorDto(string Name, string Initials, string University, string StudyProgram, string Email);
    public sealed record BlogCompanyDto(string Id, string Name, string Location);
    public sealed record BlogStoryDto(string Id, string Title, string Excerpt, IReadOnlyList<string> Content, string Category, string CategoryTitle, string Field,
        string CoverImage, string CoverAlt, BlogAuthorDto Author, bool Anonymous, bool Verified, DateTimeOffset? VerifiedAt, string? CompanyId,
        string CompanyName, string Position, int DurationMonths, string WorkMode, string Location, IReadOnlyList<string> Challenges,
        IReadOnlyList<string> Skills, DateTimeOffset PublishedAt, bool Featured, int ViewCount);
    public sealed record SetStoryVerificationRequest(bool Verified);
}
