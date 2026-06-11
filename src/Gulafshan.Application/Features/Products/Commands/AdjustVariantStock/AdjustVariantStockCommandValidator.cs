using FluentValidation;

namespace Gulafshan.Application.Features.Products.Commands.AdjustVariantStock;

internal sealed class AdjustVariantStockCommandValidator : AbstractValidator<AdjustVariantStockCommand>
{
    public AdjustVariantStockCommandValidator()
    {
        RuleFor(x => x.VariantId).NotEmpty();

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stok manfiy bo'lishi mumkin emas.");
    }
}
