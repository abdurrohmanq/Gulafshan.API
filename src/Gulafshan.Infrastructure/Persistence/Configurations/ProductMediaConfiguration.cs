using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ProductMediaConfiguration : IEntityTypeConfiguration<ProductMedia>
{
    public void Configure(EntityTypeBuilder<ProductMedia> builder)
    {
        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.Product)
            .WithMany(p => p.Media)
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Variant o'chirilsa rasm o'chmaydi — VariantId = null bo'lib umumiyga aylanadi
        builder.HasOne(m => m.Variant)
            .WithMany()
            .HasForeignKey(m => m.VariantId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(m => m.VariantId);
        builder.HasIndex(m => new { m.ProductId, m.VariantId, m.SortOrder });
        builder.HasIndex(m => new { m.ProductId, m.SortOrder });

        builder.HasIndex(m => new { m.ProductId, m.IsPrimary })
            .HasFilter("\"IsPrimary\" = true")
            .IsUnique()
            .HasDatabaseName("ix_product_media_primary_unique");

        builder.Property(m => m.OriginalUrl).HasMaxLength(500).IsRequired();
        builder.Property(m => m.MediumUrl).HasMaxLength(500);
        builder.Property(m => m.ThumbnailUrl).HasMaxLength(500);
        builder.Property(m => m.AltText).HasMaxLength(200);

        builder.Property(m => m.Type)
            .HasConversion<string>()
            .HasMaxLength(10);
    }
}
