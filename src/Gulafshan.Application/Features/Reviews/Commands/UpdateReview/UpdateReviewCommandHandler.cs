using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.UpdateReview;

internal sealed class UpdateReviewCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext,
    IProductRatingRecalculator ratingRecalculator)
    : IRequestHandler<UpdateReviewCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateReviewCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Auth.CustomerRequired;

        var review = await db.Reviews
            .FirstOrDefaultAsync(r => r.Id == request.ReviewId, cancellationToken);

        if (review is null)
            return DomainErrors.Review.NotFound;

        if (review.CustomerId != customerId.Value)
            return DomainErrors.Review.Forbidden;

        // Post-moderatsiya: tahrir holatni o'zgartirmaydi (ko'rinadigan ko'rinaveradi, yashirin yashirin qoladi).
        var isVisible = review.Status == ReviewStatus.Approved;

        review.Update(request.Rating, request.Comment);
        await db.SaveChangesAsync(cancellationToken);

        // Ko'rinadigan sharhning reytingi o'zgargan bo'lishi mumkin — qayta hisoblanadi.
        if (isVisible)
        {
            await ratingRecalculator.RecalculateAsync(review.ProductId, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }

        return Result.Updated;
    }
}
