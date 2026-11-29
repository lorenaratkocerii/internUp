namespace InternUp.Domain.Entities;

public sealed class BlogStory
{
    public string Id { get; set; } = string.Empty;
    public Guid? AuthorUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string ContentJson { get; set; } = "[]";
    public string CategoryId { get; set; } = string.Empty;
    public StoryCategory Category { get; set; } = null!;
    public string Field { get; set; } = string.Empty;
    public string CoverImage { get; set; } = string.Empty;
    public string CoverAlt { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorUniversity { get; set; } = string.Empty;
    public string AuthorStudyProgram { get; set; } = string.Empty;
    public string AuthorEmail { get; set; } = string.Empty;
    public bool Anonymous { get; set; }
    public bool Verified { get; set; }
    public DateTimeOffset? VerifiedAt { get; set; }
    public string? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
    public string WorkMode { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ChallengesJson { get; set; } = "[]";
    public string SkillsJson { get; set; } = "[]";
    public DateTimeOffset PublishedAt { get; set; }
    public bool Featured { get; set; }
    public int ViewCount { get; set; }
}
