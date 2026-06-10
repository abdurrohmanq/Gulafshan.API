using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.Categories.Commands.UpdateCategory;

internal sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nomi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(256).WithMessage("Nomi 256 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.NameRu)
            .NotEmpty().WithMessage("Ruscha nomi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(256).WithMessage("Ruscha nomi 256 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.NameEn)
            .MaximumLength(256)
            .When(x => x.NameEn is not null);

        RuleFor(x => x.NameKa)
            .MaximumLength(256)
            .When(x => x.NameKa is not null);

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug bo'sh bo'lishi mumkin emas.")
            .MaximumLength(150).WithMessage("Slug 150 ta belgidan oshmasligi kerak.")
            .Matches(ValidationPatterns.Slug)
            .WithMessage("Slug faqat kichik lotin harflar, raqamlar va defisdan iborat bo'lishi kerak.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Tarifi 2000 ta belgidan oshmasligi kerak.")
            .When(x => x.Description is not null);

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("Tartib raqami manfiy bo'lishi mumkin emas.");
    }
}
