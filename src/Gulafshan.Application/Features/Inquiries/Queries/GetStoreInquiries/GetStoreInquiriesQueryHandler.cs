using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Queries.GetStoreInquiries;

internal sealed class GetStoreInquiriesQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetStoreInquiriesQuery, ErrorOr<PagedList<InquirySummaryModel>>>
{
    public async Task<ErrorOr<PagedList<InquirySummaryModel>>> Handle(
        GetStoreInquiriesQuery request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        return await db.ProductInquiries
            .AsNoTracking()
            .Where(i => i.StoreId == storeId)
            .OrderByDescending(i => i.LastMessageAtUtc)
            .ToPagedListAsync<ProductInquiry, InquirySummaryModel>(
                request,
                query => query.Select(i => new InquirySummaryModel
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductThumbnail = i.Product.Media
                        .Where(m => m.IsPrimary)
                        .Select(m => m.ThumbnailUrl)
                        .FirstOrDefault(),
                    CustomerId = i.CustomerId,
                    CustomerName = i.Customer.FirstName + " " + i.Customer.LastName,
                    IsAnswered = i.IsAnswered,
                    LastMessageAtUtc = i.LastMessageAtUtc,
                    LastMessagePreview = i.Messages
                        .OrderByDescending(m => m.CreatedAt)
                        .Select(m => m.Content)
                        .FirstOrDefault(),
                    // Seller uchun: mijozning o'qilmagan xabarlari.
                    UnreadCount = i.Messages.Count(m => !m.IsSeller && !m.IsRead)
                }));
    }
}
