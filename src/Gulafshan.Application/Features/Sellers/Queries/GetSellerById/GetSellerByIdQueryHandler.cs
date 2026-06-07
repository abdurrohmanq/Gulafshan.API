using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellerById;

internal sealed class GetSellerByIdQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetSellerByIdQuery, ErrorOr<SellerModel>>
{
    public async Task<ErrorOr<SellerModel>> Handle(
        GetSellerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var response = await db.Sellers
            .AsNoTracking()
            .Where(s => s.Id == request.Id)
            .Select(s => new SellerModel
            {
                Id = s.Id,
                UserId = s.UserId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                MiddleName = s.MiddleName,
                Phone = s.Phone,
                TelegramUsername = s.TelegramUsername,
                AvatarUrl = s.AvatarUrl,
                Status = s.Status,
                StoreId = s.StoreId,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
            return DomainErrors.Seller.NotFound;

        if (!workContext.IsAdmin && workContext.SellerId != response.Id)
            return DomainErrors.Seller.Forbidden;

        return response;
    }
}
