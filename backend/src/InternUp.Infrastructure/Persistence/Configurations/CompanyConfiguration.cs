using InternUp.Domain.Entities;
using InternUp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("kompanite");
        builder.HasKey(company => company.Id);

        builder.Property(company => company.Id).HasMaxLength(100);
        builder.Property(company => company.Name).HasMaxLength(150).IsRequired();
        builder.Property(company => company.Industry).HasMaxLength(100).IsRequired();
        builder.Property(company => company.Location).HasMaxLength(100).IsRequired();
        builder.Property(company => company.ShortDescription).HasMaxLength(300).IsRequired();
        builder.Property(company => company.OwnerUserId).HasColumnType("char(36)").UseCollation("ascii_general_ci");
        builder.Property(company => company.Description).HasColumnType("text").IsRequired();
        builder.Property(company => company.History).HasColumnType("text").IsRequired();
        builder.Property(company => company.Website).HasMaxLength(300).IsRequired();
        builder.Property(company => company.Size).HasMaxLength(50).IsRequired();
        builder.Property(company => company.WorkMode)
            .HasConversion(mode => mode.ToDisplay(), value => WorkModeExtensions.Parse(value))
            .HasMaxLength(20)
            .HasDefaultValue(WorkMode.Hybrid)
            .HasSentinel((WorkMode)(-1))
            .IsRequired();
        builder.Property(company => company.Culture).HasColumnType("text").IsRequired();
        builder.Property(company => company.CoverImage).HasColumnType("longtext").IsRequired();
        builder.Property(company => company.CoverAlt).HasMaxLength(300).IsRequired();
        builder.Property(company => company.CoverPosition).HasMaxLength(50).IsRequired();
        builder.Property(company => company.Logo).HasColumnType("longtext").IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(company => company.OwnerUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(company => company.Technologies)
            .WithOne()
            .HasForeignKey(technology => technology.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(company => company.Technologies).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(company => company.Benefits)
            .WithOne()
            .HasForeignKey(benefit => benefit.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(company => company.Benefits).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(company => new { company.IsPartner, company.DisplayOrder });
        builder.HasIndex(company => company.OwnerUserId).IsUnique();
    }
}
