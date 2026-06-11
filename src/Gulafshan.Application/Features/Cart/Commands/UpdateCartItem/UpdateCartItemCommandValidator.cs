using FluentValidation;

namespace Gulafshan.Application.Features.Cart.Commands.UpdateCartItem;

internal sealed class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(x => x.ProductVariantId)
            .NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Miqdor 0 dan katta bo'lishi kerak. O'chirish uchun alohida amaldan foydalaning.")
            .LessThanOrEqualTo(1000).WithMessage("Miqdor 1000 tadan oshmasligi kerak.");
    }
}
