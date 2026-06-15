using FluentValidation;

namespace Gulafshan.Application.Features.Sellers.Commands.RejectSeller;

internal sealed class RejectSellerCommandValidator : AbstractValidator<RejectSellerCommand>
{
    public RejectSellerCommandValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Rad etish sababi kiritilishi shart.")
            .MaximumLength(500).WithMessage("Sabab 500 ta belgidan oshmasligi kerak.");
    }
}
