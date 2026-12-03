using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class CareerFieldConfiguration : IEntityTypeConfiguration<CareerField>
{
    public void Configure(EntityTypeBuilder<CareerField> builder)
    {
        builder.ToTable("CareerFields");
        builder.HasKey(field => field.Id);
        builder.Property(field => field.Id).HasMaxLength(100);
        builder.Property(field => field.Name).HasMaxLength(100).IsRequired();
        builder.Property(field => field.Tagline).HasMaxLength(200).IsRequired();
        builder.Property(field => field.Description).HasMaxLength(1000).IsRequired();
        builder.Property(field => field.Image).HasMaxLength(300).IsRequired();
        builder.Property(field => field.IndustriesJson).HasColumnType("longtext").IsRequired();
        builder.Property(field => field.RolesJson).HasColumnType("longtext").IsRequired();
        builder.Property(field => field.SkillsJson).HasColumnType("longtext").IsRequired();
        builder.Property(field => field.RoadmapJson).HasColumnType("longtext").IsRequired();
        builder.Property(field => field.DisplayOrder).IsRequired();
        builder.Property(field => field.IsActive).HasDefaultValue(true).IsRequired();
        builder.Property(field => field.CreatedAt).IsRequired();
        builder.HasIndex(field => field.Name).IsUnique();
        builder.HasIndex(field => new { field.IsActive, field.DisplayOrder });
    }
}
