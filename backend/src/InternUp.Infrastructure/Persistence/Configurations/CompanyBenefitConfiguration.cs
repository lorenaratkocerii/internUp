using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class CompanyBenefitConfiguration : IEntityTypeConfiguration<CompanyBenefit>
{
    public void Configure(EntityTypeBuilder<CompanyBenefit> builder)
    {
        builder.ToTable("perfitimet_kompanive");
        builder.HasKey(benefit => benefit.Id);

        builder.Property(benefit => benefit.CompanyId).HasMaxLength(100).IsRequired();
        builder.Property(benefit => benefit.Name).HasMaxLength(150).IsRequired();

        builder.HasIndex(benefit => new { benefit.CompanyId, benefit.Name }).IsUnique();
    }
}
