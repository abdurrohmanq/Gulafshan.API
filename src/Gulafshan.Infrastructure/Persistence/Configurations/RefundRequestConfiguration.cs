using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class RefundRequestConfiguration : IEntityTypeConfiguration<RefundRequest>
{
    public void Configure(EntityTypeBuilder<RefundRequest> builder)
    {
        builder.ToTable("refund_requests");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Description).HasMaxLength(1000).IsRequired();
        builder.Property(r => r.RequestedAmount).HasPrecision(18, 2);
        builder.Property(r => r.ReviewerNote).HasMaxLength(1000);
        builder.Property(r => r.Reason).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(r => r.OrderItem)
            .WithMany()
            .HasForeignKey(r => r.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Seller)
            .WithMany()
            .HasForeignKey(r => r.SellerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Media)
            .WithOne()
            .HasForeignKey(m => m.RefundRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.SellerId, r.Status });
        builder.HasIndex(r => new { r.CustomerId, r.Status });
        builder.HasIndex(r => r.OrderItemId);
    }
}

internal sealed class RefundMediaConfiguration : IEntityTypeConfiguration<RefundMedia>
{
    public void Configure(EntityTypeBuilder<RefundMedia> builder)
    {
        builder.ToTable("refund_media");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Url).HasMaxLength(500).IsRequired();
        builder.Property(m => m.ThumbnailUrl).HasMaxLength(500);
    }
}
