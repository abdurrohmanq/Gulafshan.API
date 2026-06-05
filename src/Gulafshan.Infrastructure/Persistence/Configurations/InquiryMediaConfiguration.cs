using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class InquiryMediaConfiguration : IEntityTypeConfiguration<InquiryMedia>
{
    public void Configure(EntityTypeBuilder<InquiryMedia> builder)
    {
        builder.ToTable("inquiry_media");

        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.Message)
            .WithMany(msg => msg.Media)
            .HasForeignKey(m => m.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.MessageId, m.SortOrder });

        builder.Property(m => m.OriginalUrl).HasMaxLength(500).IsRequired();
        builder.Property(m => m.MediumUrl).HasMaxLength(500);
        builder.Property(m => m.ThumbnailUrl).HasMaxLength(500);
        builder.Property(m => m.AltText).HasMaxLength(200);

        builder.Property(m => m.Type)
            .HasConversion<string>()
            .HasMaxLength(10);
    }
}
