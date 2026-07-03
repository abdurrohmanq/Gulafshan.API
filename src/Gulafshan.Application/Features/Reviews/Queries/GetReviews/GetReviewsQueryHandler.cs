using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Reviews.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Reviews.Queries.GetReviews;

/// <summary>Admin: barcha sharhlar moderatsiya uchun (ko'rinadigan/yashirilgan).</summary>
internal sealed class GetReviewsQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetReviewsQuery, ErrorOr<PagedList<ReviewModel>>>
{
    public async Task<ErrorOr<PagedList<ReviewModel>>> Handle(
        GetReviewsQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        IQueryable<Review> query = db.Reviews.AsNoTracking();

        if (request.Status is { } status)
            query = query.Where(r => r.Status == (ReviewStatus)status);

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedListAsync<Review, ReviewModel>(
                request,
                q => q.Select(r => new ReviewModel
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
