using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Sellers.Common;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerById;

internal sealed class GetSellerByIdQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetSellerByIdQuery, ErrorOr<SellerResponse>>
{
    public async Task<ErrorOr<SellerResponse>> Handle(
        GetSellerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var response = await db.Sellers
            .AsNoTracking()
            .Where(s => s.Id == request.Id && !s.IsDeleted)
            .Select(s => new SellerResponse(
                s.Id, s.UserId, s.FirstName, s.LastName, s.MiddleName,
                s.Phone, s.TelegramUsername, s.AvatarUrl, s.Status, s.StoreId, s.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
            return DomainErrors.Seller.NotFound;

        if (!workContext.IsAdmin && workContext.SellerId != response.Id)
            return DomainErrors.Seller.Forbidden;

        return response;
    }
}
