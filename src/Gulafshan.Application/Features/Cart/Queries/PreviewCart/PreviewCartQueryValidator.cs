using FluentValidation;

namespace Gulafshan.Application.Features.Cart.Queries.PreviewCart;

internal sealed class PreviewCartQueryValidator : AbstractValidator<PreviewCartQuery>
{
    public PreviewCartQueryValidator()
    {
        RuleFor(x => x.VariantIds)
            .NotEmpty().WithMessage("Kamida bitta variant ID kerak.")
            .Must(ids => ids.Count <= 100).WithMessage("Bir martada 100 tadan ko'p variant so'rab bo'lmaydi.");
    }
}
