using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Stores.Queries.Models;
using Gulafshan.Domain.Entities;
using Gulafshan.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Queries.GetStores;

internal sealed class GetStoresQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetStoresQuery, ErrorOr<PagedList<StoreModel>>>
{
    public async Task<ErrorOr<PagedList<StoreModel>>> Handle(
        GetStoresQuery request,
        CancellationToken cancellationToken)
    {
        var result = await db.Stores
            .AsNoTracking()
            .ToPagedListAsync<Store, StoreModel>(
                request,
                q => q.Select(s => new StoreModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    Slug = s.Slug,
                    PhoneNumber = s.PhoneNumber,
                    Email = s.Email,
                    About = s.About,
                    IsActive = s.IsActive,
                    LogoUrl = s.Logo != null ? s.Logo.MediumUrl : null,
                    LogoThumbnailUrl = s.Logo != null ? s.Logo.ThumbnailUrl : null,
                    CoverImageUrl = s.CoverImageUrl,
                    AddressId = s.AddressId,
                    CityName = s.Address.City.Name,
                    District = s.Address.District,
                    Street = s.Address.Street,
                    HouseNumber = s.Address.HouseNumber
                }));

        return result;
    }
}
