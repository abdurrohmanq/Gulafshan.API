using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Queries.GetInquiryById;

internal sealed class GetInquiryByIdQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
    : IRequestHandler<GetInquiryByIdQuery, ErrorOr<InquiryDetailsModel>>
{
    public async Task<ErrorOr<InquiryDetailsModel>> Handle(
        GetInquiryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var data = await db.ProductInquiries
            .AsNoTracking()
            .Where(i => i.Id == request.InquiryId)
            .Select(i => new
            {
                i.CustomerId,
                i.StoreId,
                Model = new InquiryDetailsModel
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    CustomerId = i.CustomerId,
                    CustomerName = i.Customer.FirstName + " " + i.Customer.LastName,
                    StoreId = i.StoreId,
                    StoreName = i.Store.Name,
                    IsAnswered = i.IsAnswered,
                    Messages = i.Messages
                        .OrderBy(m => m.CreatedAt)
                        .Select(m => new InquiryMessageModel
                        {
                            Id = m.Id,
                            Content = m.Content,
                            SenderName = m.SenderName,
                            IsSeller = m.IsSeller,
                            IsRead = m.IsRead,
                            CreatedAt = m.CreatedAt,
                            Media = m.Media
                                .Select(md => new InquiryMediaModel
                                {
                                    Id = md.Id,
                                    Type = md.Type,
                                    OriginalUrl = md.OriginalUrl,
                                    ThumbnailUrl = md.ThumbnailUrl
                                })
                                .ToList()
                        })
                        .ToList()
                }
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (data is null)
            return DomainErrors.Inquiry.NotFound;

        // Faqat suhbat egasi (mijoz), do'kon selleri yoki admin ko'ra oladi.
        if (!workContext.IsAdmin && workContext.StoreId != data.StoreId)
        {
            var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (customerId != data.CustomerId)
                return DomainErrors.Inquiry.Forbidden;
        }

        return data.Model;
    }
}
