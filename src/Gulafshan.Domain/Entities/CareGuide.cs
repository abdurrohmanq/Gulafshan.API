using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public sealed class CareGuide : Entity, IDeletableEntity
    {
        public Guid ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        // Enum lar — aniq, filterlanadigan
        public WateringLevel Watering { get; private set; }
        public LightLevel LightNeed { get; private set; }
        public HumidityLevel Humidity { get; private set; }
        public DifficultyLevel Difficulty { get; private set; }
        public ToxicityLevel Toxicity { get; private set; }

        // String lar — erkin format
        public string? TemperatureRange { get; private set; }
        public string? SoilType { get; private set; }
        public string? AdditionalNotes { get; private set; }
        public bool IsDeleted { get; set; }
    }
}
