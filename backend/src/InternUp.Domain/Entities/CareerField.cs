namespace InternUp.Domain.Entities;

public sealed class CareerField
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string IndustriesJson { get; set; } = "[]";
    public string RolesJson { get; set; } = "[]";
    public string SkillsJson { get; set; } = "[]";
    public string RoadmapJson { get; set; } = "[]";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
}
