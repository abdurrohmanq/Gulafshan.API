using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetMySellerStatus;

internal sealed class GetMySellerStatusQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetMySellerStatusQuery, ErrorOr<MySellerStatusModel>>
{
    public async Task<ErrorOr<MySellerStatusModel>> Handle(
        GetMySellerStatusQuery request,
        CancellationToken cancellationToken)
    {
        var model = await db.Sellers
            .AsNoTracking()
            .Where(s => s.UserId == workContext.UserId)
            .Select(s => new MySellerStatusModel
            {
                SellerId = s.Id,
                StoreId = s.StoreId,
                Status = s.Status,
                RejectionReason = s.RejectionReason,
                StoreName = s.Store.Name,
                StoreSlug = s.Store.Slug,
                FullName = s.LastName + " " + s.FirstName
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (model is null)
            return DomainErrors.Seller.NotFound;

        return model;
    }
}
