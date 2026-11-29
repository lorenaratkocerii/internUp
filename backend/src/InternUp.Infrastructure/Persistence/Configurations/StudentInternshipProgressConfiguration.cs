using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class StudentInternshipProgressConfiguration : IEntityTypeConfiguration<StudentInternshipProgress>
{
    public void Configure(EntityTypeBuilder<StudentInternshipProgress> builder)
    {
        builder.ToTable("StudentInternshipProgress");
        builder.HasKey(progress => progress.UserId);
        builder.Property(progress => progress.UserId).HasColumnType("char(36)").UseCollation("ascii_general_ci");
        builder.Property(progress => progress.InternshipTitle).HasMaxLength(150).IsRequired();
        builder.Property(progress => progress.CompanyName).HasMaxLength(150).IsRequired();
        builder.Property(progress => progress.StartDate).IsRequired();
        builder.Property(progress => progress.DurationWeeks).IsRequired();
        builder.Property(progress => progress.CurrentWeek).IsRequired();
        builder.Property(progress => progress.UpdatedAt).IsRequired();
        builder.HasOne<StudentProfile>().WithOne().HasForeignKey<StudentInternshipProgress>(progress => progress.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
