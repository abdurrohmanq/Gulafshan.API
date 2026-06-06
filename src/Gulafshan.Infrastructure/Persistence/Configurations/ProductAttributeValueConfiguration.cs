using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ProductAttributeValueConfiguration : IEntityTypeConfiguration<ProductAttributeValue>
{
    public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
    {
        builder.HasKey(w => new { w.ProductId, w.CategoryAttributeId });

        builder.HasOne(w => w.CategoryAttribute)
            .WithMany()
            .HasForeignKey(w => w.CategoryAttributeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
