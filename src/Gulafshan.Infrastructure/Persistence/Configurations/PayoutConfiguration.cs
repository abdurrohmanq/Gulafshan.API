using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class PayoutConfiguration : IEntityTypeConfiguration<Payout>
{
    public void Configure(EntityTypeBuilder<Payout> builder)
    {
        builder.ToTable("payouts");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.BankCardNumber).HasMaxLength(32);
        builder.Property(p => p.BankCardHolderName).HasMaxLength(100);
        builder.Property(p => p.ReferenceNumber).HasMaxLength(100);
        builder.Property(p => p.FailureReason).HasMaxLength(500);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(p => p.Seller)
            .WithMany()
            .HasForeignKey(p => p.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Payout ↔ earnings: SellerEarning.PayoutId FK (read-only nav uses _earnings backing field).
        builder.HasMany(p => p.Earnings)
            .WithOne()
            .HasForeignKey(e => e.PayoutId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.SellerId, p.Status });
    }
}
