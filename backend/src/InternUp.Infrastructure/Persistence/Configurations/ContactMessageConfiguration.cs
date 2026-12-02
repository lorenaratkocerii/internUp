using InternUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternUp.Infrastructure.Persistence.Configurations;

internal sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("mesazhet_kontaktit");
        builder.HasKey(message => message.Id);

        builder.Property(message => message.Id).HasMaxLength(100);
        builder.Property(message => message.Name).HasMaxLength(ContactMessage.NameMaxLength).IsRequired();
        builder.Property(message => message.Email).HasMaxLength(ContactMessage.EmailMaxLength).IsRequired();
        builder.Property(message => message.Audience).HasMaxLength(20).IsRequired();
        builder.Property(message => message.Subject).HasMaxLength(ContactMessage.SubjectMaxLength).IsRequired();
        builder.Property(message => message.Message).HasMaxLength(ContactMessage.MessageMaxLength).IsRequired();
        builder.Property(message => message.IsRead).HasDefaultValue(false).IsRequired();
        builder.Property(message => message.CreatedAt).IsRequired();

        builder.HasIndex(message => new { message.IsRead, message.CreatedAt });
    }
}
