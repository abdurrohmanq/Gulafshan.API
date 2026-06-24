using FluentValidation;

namespace Gulafshan.Application.Features.Addresses.Commands.UpdateAddress;

internal sealed class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Label).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.District).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.HouseNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ReferencePoint).MaximumLength(300);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).When(x => x.Latitude.HasValue);
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).When(x => x.Longitude.HasValue);

        RuleFor(x => x)
            .Must(x => x.Latitude.HasValue == x.Longitude.HasValue)
            .WithMessage("Koordinata to'liq bo'lishi kerak (lat va lng birga).");
    }
}
