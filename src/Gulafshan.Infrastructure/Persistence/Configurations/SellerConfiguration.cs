using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class SellerConfiguration : IEntityTypeConfiguration<Seller>
{
    public void Configure(EntityTypeBuilder<Seller> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.MiddleName)
            .HasMaxLength(100);

        builder.Property(s => s.Phone)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(s => s.SecondaryPhone)
            .HasMaxLength(20);

        builder.Property(s => s.TelegramUsername)
            .HasMaxLength(50);

        builder.Property(s => s.PassportSeries)
            .HasMaxLength(10);

        builder.Property(s => s.PassportNumber)
            .HasMaxLength(20);

        builder.Property(s => s.Pinfl)
            .HasMaxLength(14);

        builder.Property(s => s.BankCardNumber)
            .HasMaxLength(16);

        builder.Property(s => s.BankCardHolderName)
            .HasMaxLength(200);

        builder.Property(s => s.BankName)
            .HasMaxLength(100);

        builder.HasOne(s => s.Store)
            .WithMany(s => s.Sellers)
            .HasForeignKey(s => s.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Performance: frequently filtered columns
        builder.HasIndex(s => s.UserId).IsUnique();
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.IsDeleted);
        builder.HasIndex(s => new { s.Status, s.IsDeleted });
        builder.HasIndex(s => new { s.LastName, s.FirstName });
    }
}
