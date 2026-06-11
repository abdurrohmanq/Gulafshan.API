using FluentValidation;

namespace Gulafshan.Application.Features.Orders.Commands.PlaceOrder;

internal sealed class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.ShippingAddressId)
            .NotEmpty().WithMessage("Yetkazib berish manzili tanlanishi kerak.");

        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("To'lov usuli noto'g'ri.");

        RuleFor(x => x.CustomerNote)
            .MaximumLength(1000)
            .When(x => x.CustomerNote is not null);
    }
}
