using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class FaqItemConfiguration : IEntityTypeConfiguration<FaqItem>
{
    public void Configure(EntityTypeBuilder<FaqItem> builder)
    {
        builder.ToTable("FaqItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).HasMaxLength(100);
        builder.Property(item => item.Question).HasMaxLength(300).IsRequired();
        builder.Property(item => item.Answer).HasMaxLength(2000).IsRequired();
        builder.Property(item => item.DisplayOrder).IsRequired();
        builder.Property(item => item.IsActive).HasDefaultValue(true).IsRequired();
        builder.Property(item => item.CreatedAt).IsRequired();
        builder.HasIndex(item => item.Question).IsUnique();
        builder.HasIndex(item => new { item.IsActive, item.DisplayOrder });
    }
}
