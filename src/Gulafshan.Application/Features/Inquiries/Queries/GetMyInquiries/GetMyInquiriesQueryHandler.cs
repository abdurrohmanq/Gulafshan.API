using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Queries.GetMyInquiries;

internal sealed class GetMyInquiriesQueryHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<GetMyInquiriesQuery, ErrorOr<PagedList<InquirySummaryModel>>>
{
    public async Task<ErrorOr<PagedList<InquirySummaryModel>>> Handle(
        GetMyInquiriesQuery request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return PagedList.Create(new List<InquirySummaryModel>(), 0);

        return await db.ProductInquiries
            .AsNoTracking()
            .Where(i => i.CustomerId == customerId.Value)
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
                    // Mijoz uchun: seller'ning o'qilmagan xabarlari.
                    UnreadCount = i.Messages.Count(m => m.IsSeller && !m.IsRead)
                }));
    }
}
