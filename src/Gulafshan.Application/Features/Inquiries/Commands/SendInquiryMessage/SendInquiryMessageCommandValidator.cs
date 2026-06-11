using FluentValidation;

namespace Gulafshan.Application.Features.Inquiries.Commands.SendInquiryMessage;

internal sealed class SendInquiryMessageCommandValidator : AbstractValidator<SendInquiryMessageCommand>
{
    public SendInquiryMessageCommandValidator()
    {
        RuleFor(x => x.InquiryId).NotEmpty();

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Xabar bo'sh bo'lishi mumkin emas.")
            .MaximumLength(2000);
    }
}
