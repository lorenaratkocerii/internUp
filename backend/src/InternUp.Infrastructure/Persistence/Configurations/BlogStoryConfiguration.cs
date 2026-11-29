using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class BlogStoryConfiguration : IEntityTypeConfiguration<BlogStory>
{
    public void Configure(EntityTypeBuilder<BlogStory> builder)
    {
        builder.ToTable("BlogStories");
        builder.HasKey(story => story.Id);
        builder.Property(story => story.Id).HasMaxLength(100);
        builder.Property(story => story.AuthorUserId).HasColumnType("char(36)").UseCollation("ascii_general_ci");
        builder.Property(story => story.Title).HasMaxLength(110).IsRequired();
        builder.Property(story => story.Excerpt).HasMaxLength(220).IsRequired();
        builder.Property(story => story.ContentJson).HasColumnType("longtext").IsRequired();
        builder.Property(story => story.CategoryId).HasMaxLength(100).IsRequired();
        builder.Property(story => story.Field).HasMaxLength(100).IsRequired();
        builder.Property(story => story.CoverImage).HasColumnType("longtext").IsRequired();
        builder.Property(story => story.CoverAlt).HasMaxLength(300).IsRequired();
        builder.Property(story => story.AuthorName).HasMaxLength(150).IsRequired();
        builder.Property(story => story.AuthorUniversity).HasMaxLength(200).IsRequired();
        builder.Property(story => story.AuthorStudyProgram).HasMaxLength(150).IsRequired();
        builder.Property(story => story.AuthorEmail).HasMaxLength(254).IsRequired();
        builder.Property(story => story.CompanyId).HasMaxLength(100);
        builder.Property(story => story.CompanyName).HasMaxLength(200).IsRequired();
        builder.Property(story => story.Position).HasMaxLength(200).IsRequired();
        builder.Property(story => story.WorkMode).HasMaxLength(30).IsRequired();
        builder.Property(story => story.Location).HasMaxLength(150).IsRequired();
        builder.Property(story => story.ChallengesJson).HasColumnType("longtext").IsRequired();
        builder.Property(story => story.SkillsJson).HasColumnType("longtext").IsRequired();
        builder.HasOne<User>().WithMany().HasForeignKey(story => story.AuthorUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(story => story.PublishedAt);
        builder.HasOne(story => story.Category).WithMany(category => category.Stories)
            .HasForeignKey(story => story.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(story => story.CategoryId);
        builder.HasIndex(story => story.Featured);
        builder.Property(story => story.ViewCount).HasDefaultValue(0);
        builder.HasIndex(story => story.ViewCount);
    }
}
