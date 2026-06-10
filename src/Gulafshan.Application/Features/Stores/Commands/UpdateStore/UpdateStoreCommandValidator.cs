using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.Stores.Commands.UpdateStore;

internal sealed class UpdateStoreCommandValidator : AbstractValidator<UpdateStoreCommand>
{
    public UpdateStoreCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Do'kon nomi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(200).WithMessage("Do'kon nomi 200 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Tarifi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(2000).WithMessage("Tarifi 2000 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug bo'sh bo'lishi mumkin emas.")
            .MaximumLength(150).WithMessage("Slug 150 ta belgidan oshmasligi kerak.")
            .Matches(ValidationPatterns.Slug)
            .WithMessage("Slug faqat kichik lotin harflar, raqamlar va defisdan iborat bo'lishi kerak.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon raqam bo'sh bo'lishi mumkin emas.")
            .Matches(ValidationPatterns.UzbekPhone)
            .WithMessage("Telefon raqam +998XXXXXXXXX formatida bo'lishi kerak.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email formati noto'g'ri.")
            .MaximumLength(256)
            .When(x => x.Email is not null);
    }
}
