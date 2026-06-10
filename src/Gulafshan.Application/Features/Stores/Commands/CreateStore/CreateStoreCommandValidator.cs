using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.Stores.Commands.CreateStore;

internal sealed class CreateStoreCommandValidator : AbstractValidator<CreateStoreCommand>
{
    public CreateStoreCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Do'kon nomi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(200).WithMessage("Do'kon nomi 200 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Tarifi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(2000).WithMessage("Tarifi 2000 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug bo'sh bo'lishi mumkin emas.")
            .MaximumLength(150).WithMessage("Slug 150 ta belgidan oshmasligi kerak.")
            .Matches(ValidationPatterns.Slug)
            .WithMessage("Slug faqat kichik lotin harflar, raqamlar va defisdan iborat bo'lishi kerak.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon raqam bo'sh bo'lishi mumkin emas.")
            .Matches(ValidationPatterns.UzbekPhone)
            .WithMessage("Telefon raqam +998XXXXXXXXX formatida bo'lishi kerak.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email formati noto'g'ri.")
            .MaximumLength(256)
            .When(x => x.Email is not null);

        RuleFor(x => x.Address)
            .NotNull().WithMessage("Manzil ko'rsatilishi shart.")
            .SetValidator(new StoreAddressDataValidator());
    }
}

internal sealed class StoreAddressDataValidator : AbstractValidator<Common.StoreAddressData>
{
    public StoreAddressDataValidator()
    {
        RuleFor(x => x.CityId)
            .NotEmpty();

        RuleFor(x => x.District)
            .NotEmpty().WithMessage("Tuman bo'sh bo'lishi mumkin emas.")
            .MaximumLength(200);

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Ko'cha bo'sh bo'lishi mumkin emas.")
            .MaximumLength(200);

        RuleFor(x => x.HouseNumber)
            .NotEmpty().WithMessage("Uy raqami bo'sh bo'lishi mumkin emas.")
            .MaximumLength(50);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .When(x => x.Longitude.HasValue);
    }
}
