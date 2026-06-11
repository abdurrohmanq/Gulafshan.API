using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Reviews.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Queries.GetMyReviews;

internal sealed class GetMyReviewsQueryHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<GetMyReviewsQuery, ErrorOr<PagedList<ReviewModel>>>
{
    public async Task<ErrorOr<PagedList<ReviewModel>>> Handle(
        GetMyReviewsQuery request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return PagedList.Create(new List<ReviewModel>(), 0);

        return await db.Reviews
            .AsNoTracking()
            .Where(r => r.CustomerId == customerId.Value)
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedListAsync<Review, ReviewModel>(
                request,
                query => query.Select(r => new ReviewModel
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    ProductName = r.Product.Name,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer.FirstName + " " + r.Customer.LastName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    IsVerifiedPurchase = r.IsVerifiedPurchase,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    Media = r.Media
                        .Select(m => new ReviewMediaModel
                        {
                            Id = m.Id,
                            Type = m.Type,
                            OriginalUrl = m.OriginalUrl,
                            ThumbnailUrl = m.ThumbnailUrl
                        })
                        .ToList()
                }));
    }
}
