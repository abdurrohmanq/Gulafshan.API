using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class StoreLogoConfiguration : IEntityTypeConfiguration<StoreLogo>
{
    public void Configure(EntityTypeBuilder<StoreLogo> builder)
    {
        builder.ToTable("store_logos");

        builder.HasKey(l => l.Id);

        builder.HasOne(l => l.Store)
            .WithOne(s => s.Logo)
            .HasForeignKey<StoreLogo>(l => l.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(l => l.StoreId).IsUnique();

        builder.Property(l => l.OriginalUrl).HasMaxLength(500).IsRequired();
        builder.Property(l => l.MediumUrl).HasMaxLength(500).IsRequired();
        builder.Property(l => l.ThumbnailUrl).HasMaxLength(500).IsRequired();
        builder.Property(l => l.AltText).HasMaxLength(200);
    }
}
