using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Inquiries.Commands.StartInquiry;

internal sealed class StartInquiryCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<StartInquiryCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        StartInquiryCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Auth.CustomerRequired;

        var storeId = await db.Products
            .Where(p => p.Id == request.ProductId)
            .Select(p => (Guid?)p.StoreId)
            .FirstOrDefaultAsync(cancellationToken);

        if (storeId is null)
            return DomainErrors.Product.NotFound;

        var customerName = await db.Customers
            .Where(c => c.Id == customerId.Value)
            .Select(c => c.FirstName + " " + c.LastName)
            .FirstAsync(cancellationToken);

        var inquiry = ProductInquiry.Create(request.ProductId, customerId.Value, storeId.Value);
        inquiry.AddMessage(request.Content, customerName, isSeller: false);

        db.ProductInquiries.Add(inquiry);
        await db.SaveChangesAsync(cancellationToken);

        return inquiry.Id;
    }
}
