using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Products.Queries.Models;

public sealed record CareGuideModel
{
    public WateringLevel Watering { get; init; }
    public LightLevel LightNeed { get; init; }
    public HumidityLevel Humidity { get; init; }
    public DifficultyLevel Difficulty { get; init; }
    public ToxicityLevel Toxicity { get; init; }

    public string? TemperatureRange { get; init; }
    public string? SoilType { get; init; }
    public string? AdditionalNotes { get; init; }
}
