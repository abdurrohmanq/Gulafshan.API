using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class SellerEarningConfiguration : IEntityTypeConfiguration<SellerEarning>
{
    public void Configure(EntityTypeBuilder<SellerEarning> builder)
    {
        builder.ToTable("seller_earnings");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.GrossAmount).HasPrecision(18, 2);
        builder.Property(e => e.CommissionAmount).HasPrecision(18, 2);
        builder.Property(e => e.NetAmount).HasPrecision(18, 2);
        builder.Property(e => e.CommissionRate).HasPrecision(5, 4);

        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(e => e.Seller)
            .WithMany()
            .HasForeignKey(e => e.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.OrderItem)
            .WithMany()
            .HasForeignKey(e => e.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.SellerId, e.Status });          // payout: available earnings
        builder.HasIndex(e => new { e.Status, e.AvailableAtUtc });    // background release
        builder.HasIndex(e => e.OrderItemId);                        // refund lookup
    }
}
