using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Infrastructure.Persistence;

public sealed class InternUpDbContext(DbContextOptions<InternUpDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<User> Users => Set<User>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<StudentApplication> StudentApplications => Set<StudentApplication>();
    public DbSet<StudentInternshipProgress> StudentInternshipProgress => Set<StudentInternshipProgress>();
    public DbSet<UniversityProfile> UniversityProfiles => Set<UniversityProfile>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<BlogStory> BlogStories => Set<BlogStory>();
    public DbSet<StoryCategory> StoryCategories => Set<StoryCategory>();
    public DbSet<Internship> Internships => Set<Internship>();
    public DbSet<InternshipSkill> InternshipSkills => Set<InternshipSkill>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<PlatformStat> PlatformStats => Set<PlatformStat>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<CareerField> CareerFields => Set<CareerField>();
    public DbSet<FaqItem> FaqItems => Set<FaqItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InternUpDbContext).Assembly);
    }
}
