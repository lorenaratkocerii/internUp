using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class InternshipRequirementConfiguration : IEntityTypeConfiguration<InternshipRequirement>
{
    public void Configure(EntityTypeBuilder<InternshipRequirement> builder)
    {
        builder.ToTable("kerkesat_praktikave");
        builder.HasKey(requirement => requirement.Id);

        builder.Property(requirement => requirement.InternshipId).HasMaxLength(100).IsRequired();
        builder.Property(requirement => requirement.Text).HasMaxLength(500).IsRequired();

        builder.HasIndex(requirement => requirement.InternshipId);
    }
}
