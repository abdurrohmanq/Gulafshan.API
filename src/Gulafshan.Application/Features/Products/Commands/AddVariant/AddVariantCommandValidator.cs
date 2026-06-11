using FluentValidation;

namespace Gulafshan.Application.Features.Products.Commands.AddVariant;

internal sealed class AddVariantCommandValidator : AbstractValidator<AddVariantCommand>
{
    public AddVariantCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Narx 0 dan katta bo'lishi kerak.");

        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(x => x.Price)
            .WithMessage("Chegirmadan oldingi narx joriy narxdan katta bo'lishi kerak.")
            .When(x => x.CompareAtPrice.HasValue);

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stok manfiy bo'lishi mumkin emas.");

        RuleFor(x => x.Sku).MaximumLength(64).When(x => x.Sku is not null);
        RuleFor(x => x.PotSize).MaximumLength(50).When(x => x.PotSize is not null);

        RuleFor(x => x.HeightCm)
            .GreaterThan(0).When(x => x.HeightCm.HasValue);

        RuleFor(x => x.AgeMonths)
            .GreaterThan(0).When(x => x.AgeMonths.HasValue);
    }
}
