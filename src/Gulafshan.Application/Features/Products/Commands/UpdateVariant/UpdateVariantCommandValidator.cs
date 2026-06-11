using FluentValidation;

namespace Gulafshan.Application.Features.Products.Commands.UpdateVariant;

internal sealed class UpdateVariantCommandValidator : AbstractValidator<UpdateVariantCommand>
{
    public UpdateVariantCommandValidator()
    {
        RuleFor(x => x.VariantId).NotEmpty();

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Narx 0 dan katta bo'lishi kerak.");

        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(x => x.Price)
            .WithMessage("Chegirmadan oldingi narx joriy narxdan katta bo'lishi kerak.")
            .When(x => x.CompareAtPrice.HasValue);

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stok manfiy bo'lishi mumkin emas.");

        RuleFor(x => x.PotSize).MaximumLength(50).When(x => x.PotSize is not null);

        RuleFor(x => x.HeightCm)
            .GreaterThan(0).When(x => x.HeightCm.HasValue);

        RuleFor(x => x.AgeMonths)
            .GreaterThan(0).When(x => x.AgeMonths.HasValue);
    }
}
