using FluentValidation;

namespace Gulafshan.Application.Features.Payouts.Commands.FailPayout;

public sealed class FailPayoutCommandValidator : AbstractValidator<FailPayoutCommand>
{
    public FailPayoutCommandValidator()
    {
        RuleFor(x => x.PayoutId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
