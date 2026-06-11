using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Commands.MarkInquiryRead;

internal sealed class MarkInquiryReadCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
    : IRequestHandler<MarkInquiryReadCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        MarkInquiryReadCommand request,
        CancellationToken cancellationToken)
    {
        var inquiry = await db.ProductInquiries
            .AsNoTracking()
            .Where(i => i.Id == request.InquiryId)
            .Select(i => new { i.StoreId, i.CustomerId })
            .FirstOrDefaultAsync(cancellationToken);

        if (inquiry is null)
            return DomainErrors.Inquiry.NotFound;

        bool readerIsCustomer;
        if (workContext.StoreId is { } currentStoreId && currentStoreId == inquiry.StoreId)
        {
            readerIsCustomer = false;
        }
        else
        {
            var currentCustomerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (currentCustomerId != inquiry.CustomerId)
                return DomainErrors.Inquiry.Forbidden;

            readerIsCustomer = true;
        }

        // Mijoz seller xabarlarini, seller esa mijoz xabarlarini o'qilgan deb belgilaydi.
        await db.InquiryMessages
            .Where(m => m.InquiryId == request.InquiryId
                        && m.IsSeller == readerIsCustomer
                        && !m.IsRead)
            .ExecuteUpdateAsync(
                calls => calls.SetProperty(m => m.IsRead, true),
                cancellationToken);

        return Result.Updated;
    }
}
