using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.RejectReview;

internal sealed class RejectReviewCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IProductRatingRecalculator ratingRecalculator)
    : IRequestHandler<RejectReviewCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        RejectReviewCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var review = await db.Reviews
            .FirstOrDefaultAsync(r => r.Id == request.ReviewId, cancellationToken);

        if (review is null)
            return DomainErrors.Review.NotFound;

        var wasApproved = review.Status == ReviewStatus.Approved;
        review.Reject();
        await db.SaveChangesAsync(cancellationToken);

        // Ko'rinadigan sharh yashirildi — reytingdan chiqariladi (o'zgarish saqlangach hisoblanadi).
        if (wasApproved)
        {
            await ratingRecalculator.RecalculateAsync(review.ProductId, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }

        return Result.Updated;
    }
}
