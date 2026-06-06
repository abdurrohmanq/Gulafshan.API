using FluentValidation;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomer;

internal sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Ism bo'sh bo'lishi mumkin emas.")
            .MaximumLength(100).WithMessage("Ism 100 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Familiya bo'sh bo'lishi mumkin emas.")
            .MaximumLength(100).WithMessage("Familiya 100 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.MiddleName)
            .MaximumLength(100).WithMessage("Otasining ismi 100 ta belgidan oshmasligi kerak.")
            .When(x => x.MiddleName is not null);
    }
}
