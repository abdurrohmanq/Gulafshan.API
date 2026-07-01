using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class BannerConfiguration : IEntityTypeConfiguration<Banner>
{
    public void Configure(EntityTypeBuilder<Banner> builder)
    {
        builder.ToTable("banners");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.ImagePath).HasMaxLength(500);
        builder.Property(b => b.Title).HasMaxLength(200);

        builder.HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Bosh sahifa so'rovi: faol bannerlarni tartib bo'yicha olish.
        builder.HasIndex(b => new { b.IsActive, b.SortOrder });
    }
}
