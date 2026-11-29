using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class StoryCategoryConfiguration : IEntityTypeConfiguration<StoryCategory>
{
    public void Configure(EntityTypeBuilder<StoryCategory> builder)
    {
        builder.ToTable("StoryCategories");
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Id).HasMaxLength(100);
        builder.Property(category => category.Title).HasMaxLength(120).IsRequired();
        builder.Property(category => category.Description).HasMaxLength(500).IsRequired();
        builder.Property(category => category.Icon).HasMaxLength(80).IsRequired();
        builder.Property(category => category.DisplayOrder).IsRequired();
        builder.Property(category => category.IsActive).HasDefaultValue(true).IsRequired();
        builder.Property(category => category.CreatedAt).IsRequired();
        builder.HasIndex(category => new { category.IsActive, category.DisplayOrder });
    }
}
