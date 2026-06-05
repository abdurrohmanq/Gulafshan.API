using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class ProductInquiryConfiguration : IEntityTypeConfiguration<ProductInquiry>
{
    public void Configure(EntityTypeBuilder<ProductInquiry> builder)
    {
        builder.ToTable("product_inquiries");

        builder.HasKey(i => i.Id);

        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Customer)
            .WithMany()
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Store)
            .WithMany()
            .HasForeignKey(i => i.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => new { i.ProductId, i.CustomerId });
        builder.HasIndex(i => i.LastMessageAtUtc);

        builder.Navigation(i => i.Messages)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
