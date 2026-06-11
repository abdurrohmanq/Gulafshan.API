using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        // Savat User-level: kalit (UserId, ProductVariantId). UserId — Identity service'dagi
        // foydalanuvchi; bu API'da Users jadvali yo'q, shuning uchun FK ham yo'q.
        builder.HasKey(c => new { c.UserId, c.ProductVariantId });

        builder.HasOne(c => c.ProductVariant)
            .WithMany()
            .HasForeignKey(c => c.ProductVariantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.UserId);
        builder.HasIndex(c => c.AddedAtUtc);
    }
}
