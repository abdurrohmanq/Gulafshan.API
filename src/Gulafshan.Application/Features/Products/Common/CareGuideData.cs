using FluentValidation;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Products.Common;

/// <summary>
/// Mahsulot uchun parvarish qo'llanmasi ma'lumotlari.
/// </summary>
public sealed record CareGuideData(
    WateringLevel Watering,
    LightLevel LightNeed,
    HumidityLevel Humidity,
    DifficultyLevel Difficulty,
    ToxicityLevel Toxicity,
    string? TemperatureRange,
    string? SoilType,
    string? AdditionalNotes);

internal sealed class CareGuideDataValidator : AbstractValidator<CareGuideData>
{
    public CareGuideDataValidator()
    {
        RuleFor(x => x.Watering).IsInEnum();
        RuleFor(x => x.LightNeed).IsInEnum();
        RuleFor(x => x.Humidity).IsInEnum();
        RuleFor(x => x.Difficulty).IsInEnum();
        RuleFor(x => x.Toxicity).IsInEnum();

        RuleFor(x => x.TemperatureRange)
            .MaximumLength(50)
            .When(x => x.TemperatureRange is not null);

        RuleFor(x => x.SoilType)
            .MaximumLength(200)
            .When(x => x.SoilType is not null);

        RuleFor(x => x.AdditionalNotes)
            .MaximumLength(2000)
            .When(x => x.AdditionalNotes is not null);
    }
}
