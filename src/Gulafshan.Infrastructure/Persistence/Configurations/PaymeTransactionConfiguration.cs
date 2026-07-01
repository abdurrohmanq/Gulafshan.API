using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class PaymeTransactionConfiguration : IEntityTypeConfiguration<PaymeTransaction>
{
    public void Configure(EntityTypeBuilder<PaymeTransaction> builder)
    {
        builder.ToTable("payme_transactions");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.PaymeTransactionId).HasMaxLength(100);

        builder.HasOne(t => t.Payment)
            .WithMany()
            .HasForeignKey(t => t.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Payme id bo'yicha qidiruv (GetByPaymeId) — eng ko'p ishlatiladigan.
        builder.HasIndex(t => t.PaymeTransactionId).IsUnique();
        // Bir buyurtma bo'yicha Created tranzaksiyani topish.
        builder.HasIndex(t => new { t.PaymentId, t.State });
        // GetStatement vaqt oralig'i bo'yicha.
        builder.HasIndex(t => t.CreateTime);
    }
}
