using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(s => s.Slug)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(s => s.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(s => s.Email)
            .HasMaxLength(256);

        builder.Property(s => s.CoverImageUrl)
            .HasMaxLength(500);

        builder.HasOne(s => s.Address)
            .WithMany()
            .HasForeignKey(s => s.AddressId)
            .OnDelete(DeleteBehavior.Restrict);

        // Performance: frequently filtered columns
        builder.HasIndex(s => s.Slug)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(s => new { s.IsActive, s.IsDeleted });
    }
}
