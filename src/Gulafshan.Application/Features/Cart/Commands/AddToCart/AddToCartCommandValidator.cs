using FluentValidation;

namespace Gulafshan.Application.Features.Cart.Commands.AddToCart;

internal sealed class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
{
    public AddToCartCommandValidator()
    {
        RuleFor(x => x.ProductVariantId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Miqdor 0 dan katta bo'lishi kerak.")
            .LessThanOrEqualTo(1000).WithMessage("Bir martada 1000 tadan ko'p qo'shib bo'lmaydi.");
    }
}
