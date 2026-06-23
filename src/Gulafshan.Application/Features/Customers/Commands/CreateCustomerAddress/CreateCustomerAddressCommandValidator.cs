using FluentValidation;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomerAddress;

internal sealed class CreateCustomerAddressCommandValidator : AbstractValidator<CreateCustomerAddressCommand>
{
    public CreateCustomerAddressCommandValidator()
    {
        RuleFor(x => x.CityId)
            .NotEmpty();

        RuleFor(x => x.District)
            .NotEmpty().WithMessage("Tuman kiritilishi shart.")
            .MaximumLength(100);

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Ko'cha kiritilishi shart.")
            .MaximumLength(200);

        RuleFor(x => x.HouseNumber)
            .NotEmpty().WithMessage("Uy raqami kiritilishi shart.")
            .MaximumLength(50);

        RuleFor(x => x.ReferencePoint)
            .MaximumLength(300);

        RuleFor(x => x.Label)
            .MaximumLength(50);
    }
}
