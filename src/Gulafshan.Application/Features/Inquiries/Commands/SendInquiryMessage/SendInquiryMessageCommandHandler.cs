using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Commands.SendInquiryMessage;

internal sealed class SendInquiryMessageCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext)
    : IRequestHandler<SendInquiryMessageCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        SendInquiryMessageCommand request,
        CancellationToken cancellationToken)
    {
        var inquiry = await db.ProductInquiries
            .FirstOrDefaultAsync(i => i.Id == request.InquiryId, cancellationToken);

        if (inquiry is null)
            return DomainErrors.Inquiry.NotFound;

        var sender = await ResolveSenderAsync(inquiry.StoreId, inquiry.CustomerId, cancellationToken);
        if (sender.IsError)
            return sender.Errors;

        var (isSeller, senderName) = sender.Value;
        var message = inquiry.AddMessage(request.Content, senderName, isSeller);
        db.InquiryMessages.Add(message);

        await db.SaveChangesAsync(cancellationToken);

        return message.Id;
    }

    /// <summary>Yuboruvchi seller (do'kon egasi) yoki customer (suhbat egasi) ekanligini aniqlaydi.</summary>
    private async Task<ErrorOr<(bool IsSeller, string Name)>> ResolveSenderAsync(
        Guid storeId,
        Guid customerId,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is { } currentStoreId && currentStoreId == storeId)
        {
            var storeName = await db.Stores
                .Where(s => s.Id == storeId)
                .Select(s => s.Name)
                .FirstAsync(cancellationToken);

            return (true, storeName);
        }

        var currentCustomerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (currentCustomerId == customerId)
        {
            var customerName = await db.Customers
                .Where(c => c.Id == customerId)
                .Select(c => c.FirstName + " " + c.LastName)
                .FirstAsync(cancellationToken);

            return (false, customerName);
        }

        return DomainErrors.Inquiry.Forbidden;
    }
}
