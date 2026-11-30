using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class CompanyTechnologyConfiguration : IEntityTypeConfiguration<CompanyTechnology>
{
    public void Configure(EntityTypeBuilder<CompanyTechnology> builder)
    {
        builder.ToTable("teknologjite_kompanive");
        builder.HasKey(technology => technology.Id);

        builder.Property(technology => technology.CompanyId).HasMaxLength(100).IsRequired();
        builder.Property(technology => technology.Name).HasMaxLength(60).IsRequired();

        builder.HasIndex(technology => new { technology.CompanyId, technology.Name }).IsUnique();
    }
}
