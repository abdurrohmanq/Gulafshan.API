using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(p => p.Slug)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.ShortDescription)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(p => p.AverageRating)
            .HasPrecision(3, 2);

        builder.HasOne(p => p.Store)
            .WithMany()
            .HasForeignKey(p => p.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.CareGuide)
            .WithOne(g => g.Product)
            .HasForeignKey<CareGuide>(g => g.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Variants)
            .WithOne(v => v.Product)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Performance: frequently filtered columns
        builder.HasIndex(p => p.Slug)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(p => new { p.StoreId, p.IsDeleted });
        builder.HasIndex(p => new { p.CategoryId, p.IsDeleted });
        builder.HasIndex(p => p.IsFeatured);
    }
}
