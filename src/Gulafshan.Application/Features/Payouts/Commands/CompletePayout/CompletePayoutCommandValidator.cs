using FluentValidation;

namespace Gulafshan.Application.Features.Payouts.Commands.CompletePayout;

public sealed class CompletePayoutCommandValidator : AbstractValidator<CompletePayoutCommand>
{
    public CompletePayoutCommandValidator()
    {
        RuleFor(x => x.PayoutId).NotEmpty();
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(100);
    }
}
