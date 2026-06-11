using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.CreateCategoryAttribute;

internal sealed class CreateCategoryAttributeCommandValidator
    : AbstractValidator<CreateCategoryAttributeCommand>
{
    public CreateCategoryAttributeCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Atribut nomi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(100);

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug bo'sh bo'lishi mumkin emas.")
            .MaximumLength(100)
            .Matches(ValidationPatterns.Slug)
            .WithMessage("Slug faqat kichik harf, raqam va '-' dan iborat bo'lishi kerak.");

        RuleFor(x => x.Type).IsInEnum();

        RuleFor(x => x.Unit).MaximumLength(30).When(x => x.Unit is not null);

        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
