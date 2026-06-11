using FluentValidation;

namespace Gulafshan.Application.Features.Inquiries.Commands.StartInquiry;

internal sealed class StartInquiryCommandValidator : AbstractValidator<StartInquiryCommand>
{
    public StartInquiryCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Xabar bo'sh bo'lishi mumkin emas.")
            .MaximumLength(2000);
    }
}
