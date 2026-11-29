using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class StudentApplicationConfiguration : IEntityTypeConfiguration<StudentApplication>
{
    public void Configure(EntityTypeBuilder<StudentApplication> builder)
    {
        builder.ToTable("StudentApplications");
        builder.HasKey(application => application.Id);
        builder.Property(application => application.Id).HasMaxLength(100);
        builder.Property(application => application.StudentUserId).HasColumnType("char(36)").UseCollation("ascii_general_ci");
        builder.Property(application => application.InternshipId).HasMaxLength(100).IsRequired();
        builder.Property(application => application.Cv).HasMaxLength(500).IsRequired();
        builder.Property(application => application.CoverLetter).HasMaxLength(500).IsRequired();
        builder.Property(application => application.Message).HasMaxLength(2000).IsRequired();
        builder.Property(application => application.Status).HasMaxLength(30).IsRequired();
        builder.Property(application => application.SubmittedAt).IsRequired();
        builder.Property(application => application.UpdatedAt).IsRequired();
        builder.HasOne<StudentProfile>().WithMany().HasForeignKey(application => application.StudentUserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Internship>().WithMany().HasForeignKey(application => application.InternshipId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(application => new { application.StudentUserId, application.InternshipId }).IsUnique();
        builder.HasIndex(application => new { application.StudentUserId, application.SubmittedAt });
        builder.HasIndex(application => new { application.InternshipId, application.Status });
    }
}
