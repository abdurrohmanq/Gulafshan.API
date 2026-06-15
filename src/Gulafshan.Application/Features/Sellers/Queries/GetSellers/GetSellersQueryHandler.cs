using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellers;

internal sealed class GetSellersQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSellersQuery, ErrorOr<PagedList<SellerModel>>>
{
    public async Task<ErrorOr<PagedList<SellerModel>>> Handle(
        GetSellersQuery request,
        CancellationToken cancellationToken)
    {
        var result = await db.Sellers
            .AsNoTracking()
            .ToPagedListAsync<Seller, SellerModel>(
                request,
                q => q.Select(s => new SellerModel
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    MiddleName = s.MiddleName,
                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,
                    AvatarUrl = s.AvatarUrl,
                    Phone = s.Phone,
                    SecondaryPhone = s.SecondaryPhone,
                    TelegramUsername = s.TelegramUsername,
                    PassportSeries = s.PassportSeries,
                    PassportNumber = s.PassportNumber,
                    Pinfl = s.Pinfl,
                    BankName = s.BankName,
                    BankCardNumber = s.BankCardNumber,
                    BankCardHolderName = s.BankCardHolderName,
                    Status = s.Status,
                    RejectionReason = s.RejectionReason,
                    StoreId = s.StoreId,
                    StoreName = s.Store.Name,
                    CreatedAt = s.CreatedAt
                }));

        return result;
    }
}
