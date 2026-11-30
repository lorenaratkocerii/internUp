using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class InternshipResponsibilityConfiguration : IEntityTypeConfiguration<InternshipResponsibility>
{
    public void Configure(EntityTypeBuilder<InternshipResponsibility> builder)
    {
        builder.ToTable("pergjegjesite_praktikave");
        builder.HasKey(responsibility => responsibility.Id);

        builder.Property(responsibility => responsibility.InternshipId).HasMaxLength(100).IsRequired();
        builder.Property(responsibility => responsibility.Text).HasMaxLength(500).IsRequired();

        builder.HasIndex(responsibility => responsibility.InternshipId);
    }
}
