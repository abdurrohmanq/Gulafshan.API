using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class CategoryAttributeConfiguration : IEntityTypeConfiguration<CategoryAttribute>
{
    public void Configure(EntityTypeBuilder<CategoryAttribute> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.Slug)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.Unit)
            .HasMaxLength(30);

        // Select turi uchun variantlar — PostgreSQL text[] massivi.
        builder.Property(a => a.Options)
            .HasColumnType("text[]");

        // Bir kategoriyada slug takrorlanmasin.
        builder.HasIndex(a => new { a.CategoryId, a.Slug }).IsUnique();
        builder.HasIndex(a => new { a.CategoryId, a.IsFilterable });
    }
}
