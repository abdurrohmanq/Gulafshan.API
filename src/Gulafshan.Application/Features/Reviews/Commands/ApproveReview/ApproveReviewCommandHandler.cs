using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.ApproveReview;

internal sealed class ApproveReviewCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IProductRatingRecalculator ratingRecalculator)
    : IRequestHandler<ApproveReviewCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        ApproveReviewCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var review = await db.Reviews
            .FirstOrDefaultAsync(r => r.Id == request.ReviewId, cancellationToken);

        if (review is null)
            return DomainErrors.Review.NotFound;

        review.Approve();
        await db.SaveChangesAsync(cancellationToken);

        // Reyting DB'dagi holatdan hisoblanadi — o'zgarish avval saqlanadi.
        await ratingRecalculator.RecalculateAsync(review.ProductId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
