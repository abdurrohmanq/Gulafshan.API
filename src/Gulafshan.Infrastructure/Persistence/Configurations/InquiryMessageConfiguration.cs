using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class InquiryMessageConfiguration : IEntityTypeConfiguration<InquiryMessage>
{
    public void Configure(EntityTypeBuilder<InquiryMessage> builder)
    {
        builder.ToTable("inquiry_messages");

        builder.HasKey(m => m.Id);

        builder.HasOne(m => m.Inquiry)
            .WithMany(i => i.Messages)
            .HasForeignKey(m => m.InquiryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => m.InquiryId);

        builder.Property(m => m.Content).HasMaxLength(2000).IsRequired();
        builder.Property(m => m.SenderName).HasMaxLength(200).IsRequired();

        builder.Navigation(m => m.Media)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
