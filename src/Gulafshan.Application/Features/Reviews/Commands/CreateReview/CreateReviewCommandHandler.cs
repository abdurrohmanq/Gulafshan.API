using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Commands.CreateReview;

internal sealed class CreateReviewCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext,
    IProductRatingRecalculator ratingRecalculator)
    : IRequestHandler<CreateReviewCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateReviewCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Auth.CustomerRequired;

        // Buyurtma elementi mijozniki, yetkazilgan va mahsulotini aniqlaymiz.
        var orderItem = await db.OrderItems
            .Where(i => i.Id == request.OrderItemId)
            .Select(i => new
            {
                i.Status,
                ProductId = i.Variant.ProductId,
                OrderCustomerId = i.Order.CustomerId
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (orderItem is null)
            return DomainErrors.OrderItem.NotFound;

        if (orderItem.OrderCustomerId != customerId.Value)
            return DomainErrors.Review.Forbidden;

        if (orderItem.Status != OrderItemStatus.Delivered)
            return DomainErrors.Review.NotPurchased;

        var alreadyReviewed = await db.Reviews
            .AnyAsync(r => r.OrderItemId == request.OrderItemId, cancellationToken);

        if (alreadyReviewed)
            return DomainErrors.Review.AlreadyReviewed;

        var review = Review.Create(
            customerId.Value,
            orderItem.ProductId,
            request.OrderItemId,
            request.Rating,
            request.Comment);

        db.Reviews.Add(review);
        await db.SaveChangesAsync(cancellationToken);

        // Post-moderatsiya: sharh darhol ko'rinadi, shuning uchun reyting ham darhol yangilanadi.
        // Recalculator DB'dan o'qigani uchun sharh avval saqlanadi.
        await ratingRecalculator.RecalculateAsync(review.ProductId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return review.Id;
    }
}
