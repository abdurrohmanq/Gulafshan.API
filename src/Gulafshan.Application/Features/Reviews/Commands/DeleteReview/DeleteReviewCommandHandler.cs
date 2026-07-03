using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.DeleteReview;

internal sealed class DeleteReviewCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext,
    IProductRatingRecalculator ratingRecalculator)
    : IRequestHandler<DeleteReviewCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteReviewCommand request,
        CancellationToken cancellationToken)
    {
        var review = await db.Reviews
            .FirstOrDefaultAsync(r => r.Id == request.ReviewId, cancellationToken);

        if (review is null)
            return DomainErrors.Review.NotFound;

        if (!workContext.IsAdmin)
        {
            var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (review.CustomerId != customerId)
                return DomainErrors.Review.Forbidden;
        }

        var wasApproved = review.Status == ReviewStatus.Approved;

        // Soft-delete (tracked) — global filter chiqaradi.
        review.IsDeleted = true;
        await db.SaveChangesAsync(cancellationToken);

        // Ko'rinadigan sharh o'chirildi — reytingdan chiqariladi (o'chirish saqlangach hisoblanadi).
        if (wasApproved)
        {
            await ratingRecalculator.RecalculateAsync(review.ProductId, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }

        return Result.Deleted;
    }
}
