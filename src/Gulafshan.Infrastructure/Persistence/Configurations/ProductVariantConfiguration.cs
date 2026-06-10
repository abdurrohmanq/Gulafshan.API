using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Sku)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(v => v.Price)
            .HasPrecision(18, 2);

        builder.Property(v => v.CompareAtPrice)
            .HasPrecision(18, 2);

        builder.Property(v => v.PotSize)
            .HasMaxLength(50);

        // Performance: frequently filtered columns
        builder.HasIndex(v => new { v.ProductId, v.IsDefault });
        builder.HasIndex(v => new { v.ProductId, v.IsActive });
    }
}
