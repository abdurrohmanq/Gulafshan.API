using FluentValidation;

namespace Gulafshan.Application.Features.Reviews.Commands.CreateReview;

internal sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.OrderItemId).NotEmpty();

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Reyting 1 dan 5 gacha bo'lishi kerak.");

        RuleFor(x => x.Comment)
            .MaximumLength(2000).When(x => x.Comment is not null);
    }
}
