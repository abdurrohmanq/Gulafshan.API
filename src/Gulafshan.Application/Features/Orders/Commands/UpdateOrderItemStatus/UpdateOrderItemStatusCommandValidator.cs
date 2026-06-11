using FluentValidation;

namespace Gulafshan.Application.Features.Orders.Commands.UpdateOrderItemStatus;

internal sealed class UpdateOrderItemStatusCommandValidator
    : AbstractValidator<UpdateOrderItemStatusCommand>
{
    public UpdateOrderItemStatusCommandValidator()
    {
        RuleFor(x => x.OrderItemId)
            .NotEmpty();

        RuleFor(x => x.TargetStatus)
            .IsInEnum().WithMessage("Holat noto'g'ri.");

        RuleFor(x => x.TrackingNumber)
            .MaximumLength(100)
            .When(x => x.TrackingNumber is not null);
    }
}
