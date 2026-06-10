using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public sealed class CareGuide : Entity, IDeletableEntity
    {
        private CareGuide() { }

        public Guid ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        // Enum lar — aniq, filterlanadigan
        /// <summary>
        /// O'simlikning sug'orish talablari.
        /// Masalan, "Kam sug'orish", "O'rtacha sug'orish", "Ko'p sug'orish".
        /// </summary>
        public WateringLevel Watering { get; private set; }

        /// <summary>
        /// O'simlikning yorug'lik talablari.
        /// </summary>
        public LightLevel LightNeed { get; private set; }

        /// <summary>
        /// O'simlikning namlik talablari.
        /// </summary>
        public HumidityLevel Humidity { get; private set; }

        /// <summary>
        /// O'simlikning parvarish qilish qiyinligi.
        /// </summary>
        public DifficultyLevel Difficulty { get; private set; }

        /// <summary>
        /// O'simlikning toksiklik darajasi. 
        /// Bu o'simlikning insonlar yoki hayvonlar uchun qanchalik xavfli ekanligini ko'rsatadi.
        /// </summary>
        public ToxicityLevel Toxicity { get; private set; }

        // String lar — erkin format
        /// <summary>
        /// O'simlikning optimal harorat oralig'i.
        /// Masalan, "15-25°C" yoki "60-75°F".
        /// </summary>
        public string? TemperatureRange { get; private set; }

        /// <summary>
        /// O'simlikning optimal tuproq turi.
        /// </summary>
        public string? SoilType { get; private set; }

        /// <summary>
        /// O'simlikning o'sish tezligi va maksimal o'lchamlari.
        /// </summary>
        public string? AdditionalNotes { get; private set; }
        public bool IsDeleted { get; set; }

        public static CareGuide Create(
            Guid productId,
            WateringLevel watering,
            LightLevel lightNeed,
            HumidityLevel humidity,
            DifficultyLevel difficulty,
            ToxicityLevel toxicity,
            string? temperatureRange,
            string? soilType,
            string? additionalNotes)
            => new()
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                Watering = watering,
                LightNeed = lightNeed,
                Humidity = humidity,
                Difficulty = difficulty,
                Toxicity = toxicity,
                TemperatureRange = temperatureRange,
                SoilType = soilType,
                AdditionalNotes = additionalNotes
            };

        public void Update(
            WateringLevel watering,
            LightLevel lightNeed,
            HumidityLevel humidity,
            DifficultyLevel difficulty,
            ToxicityLevel toxicity,
            string? temperatureRange,
            string? soilType,
            string? additionalNotes)
        {
            Watering = watering;
            LightNeed = lightNeed;
            Humidity = humidity;
            Difficulty = difficulty;
            Toxicity = toxicity;
            TemperatureRange = temperatureRange;
            SoilType = soilType;
            AdditionalNotes = additionalNotes;
        }
    }
}
