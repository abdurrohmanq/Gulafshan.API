using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gulafshan.Infrastructure.Persistence.Configurations;

internal sealed class CareGuideConfiguration : IEntityTypeConfiguration<CareGuide>
{
    public void Configure(EntityTypeBuilder<CareGuide> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.TemperatureRange)
            .HasMaxLength(50);

        builder.Property(g => g.SoilType)
            .HasMaxLength(200);

        builder.Property(g => g.AdditionalNotes)
            .HasMaxLength(2000);
    }
}
