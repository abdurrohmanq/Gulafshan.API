using FluentValidation;

namespace Gulafshan.Application.Features.Sellers.Commands.UpdateSeller;

internal sealed class UpdateSellerCommandValidator : AbstractValidator<UpdateSellerCommand>
{
    public UpdateSellerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Ism bo'sh bo'lishi mumkin emas.")
            .MaximumLength(100).WithMessage("Ism 100 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Familiya bo'sh bo'lishi mumkin emas.")
            .MaximumLength(100).WithMessage("Familiya 100 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefon raqam bo'sh bo'lishi mumkin emas.")
            .Matches(@"^\+998\d{9}$").WithMessage("Telefon raqam +998XXXXXXXXX formatida bo'lishi kerak.");

        RuleFor(x => x.Pinfl)
            .Length(14).WithMessage("PINFL 14 ta raqamdan iborat bo'lishi kerak.")
            .Matches(@"^\d+$").WithMessage("PINFL faqat raqamlardan iborat bo'lishi kerak.")
            .When(x => x.Pinfl is not null);

        RuleFor(x => x.BankCardNumber)
            .Length(16).WithMessage("Karta raqami 16 ta raqamdan iborat bo'lishi kerak.")
            .Matches(@"^\d+$").WithMessage("Karta raqami faqat raqamlardan iborat bo'lishi kerak.")
            .When(x => x.BankCardNumber is not null);
    }
}
