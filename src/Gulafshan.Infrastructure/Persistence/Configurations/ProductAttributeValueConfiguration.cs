using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ProductAttributeValueConfiguration : IEntityTypeConfiguration<ProductAttributeValue>
{
    public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
    {
        builder.HasKey(w => new { w.ProductId, w.CategoryAttributeId });

        builder.Property(w => w.Value)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasOne(w => w.CategoryAttribute)
            .WithMany()
            .HasForeignKey(w => w.CategoryAttributeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Mahsulot o'chsa qiymatlari ham o'chsin.
        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(w => w.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Qiymat bo'yicha filtrlash uchun (Postgres tomonda; ES asosiy yo'l).
        builder.HasIndex(w => w.CategoryAttributeId);
    }
}
