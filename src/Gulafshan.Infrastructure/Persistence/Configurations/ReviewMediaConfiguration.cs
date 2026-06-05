using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ReviewMediaConfiguration : IEntityTypeConfiguration<ReviewMedia>
{
    public void Configure(EntityTypeBuilder<ReviewMedia> builder)
    {
        builder.ToTable("review_media");

        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.Review)
            .WithMany(r => r.Media)
            .HasForeignKey(m => m.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.ReviewId, m.SortOrder });

        builder.Property(m => m.OriginalUrl).HasMaxLength(500).IsRequired();
        builder.Property(m => m.MediumUrl).HasMaxLength(500);
        builder.Property(m => m.ThumbnailUrl).HasMaxLength(500);
        builder.Property(m => m.AltText).HasMaxLength(200);

        builder.Property(m => m.Type)
            .HasConversion<string>()
            .HasMaxLength(10);
    }
}
