using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Type)
            .HasConversion<string>()
            .HasMaxLength(40);

        builder.Property(n => n.Title).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Message).HasMaxLength(1000).IsRequired();
        builder.Property(n => n.Data).HasMaxLength(2000);
        builder.Property(n => n.ActionUrl).HasMaxLength(500);

        // O'qilmaganlarni recipient bo'yicha, eng yangi birinchi — tez topish uchun.
        builder.HasIndex(n => new { n.RecipientUserId, n.IsRead, n.CreatedAtUtc });
        builder.HasIndex(n => n.RecipientUserId);
    }
}
