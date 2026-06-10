using Gulafshan.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Type)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Content)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(m => m.Error)
            .HasMaxLength(4000);

        // Processor faqat ishlanmagan yozuvlarni so'raydi — filtered index polling'ni tezlashtiradi.
        builder.HasIndex(m => m.OccurredOnUtc)
            .HasFilter("\"ProcessedOnUtc\" IS NULL");
    }
}
