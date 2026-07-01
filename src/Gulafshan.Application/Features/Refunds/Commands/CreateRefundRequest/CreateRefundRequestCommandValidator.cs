using FluentValidation;

namespace Gulafshan.Application.Features.Refunds.Commands.CreateRefundRequest;

public sealed class CreateRefundRequestCommandValidator : AbstractValidator<CreateRefundRequestCommand>
{
    public CreateRefundRequestCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Reason).IsInEnum();
    }
}
