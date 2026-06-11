using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.UpdateCategoryAttribute;

internal sealed class UpdateCategoryAttributeCommandValidator
    : AbstractValidator<UpdateCategoryAttributeCommand>
{
    public UpdateCategoryAttributeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(100);

        RuleFor(x => x.Slug)
            .NotEmpty().MaximumLength(100)
            .Matches(ValidationPatterns.Slug)
            .WithMessage("Slug faqat kichik harf, raqam va '-' dan iborat bo'lishi kerak.");

        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Unit).MaximumLength(30).When(x => x.Unit is not null);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
