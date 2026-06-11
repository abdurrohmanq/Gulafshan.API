using FluentValidation;

namespace Gulafshan.Application.Features.Reviews.Commands.UpdateReview;

internal sealed class UpdateReviewCommandValidator : AbstractValidator<UpdateReviewCommand>
{
    public UpdateReviewCommandValidator()
    {
        RuleFor(x => x.ReviewId).NotEmpty();

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Reyting 1 dan 5 gacha bo'lishi kerak.");

        RuleFor(x => x.Comment)
            .MaximumLength(2000).When(x => x.Comment is not null);
    }
}
