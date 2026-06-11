using FluentValidation;

namespace Gulafshan.Application.Features.Payments.Commands.FailPayment;

internal sealed class FailPaymentCommandValidator : AbstractValidator<FailPaymentCommand>
{
    public FailPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotEmpty();

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Sabab ko'rsatilishi kerak.")
            .MaximumLength(1000);
    }
}
