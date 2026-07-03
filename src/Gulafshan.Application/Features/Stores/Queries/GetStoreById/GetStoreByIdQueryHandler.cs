using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Stores.Queries.Models;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Stores.Queries.GetStoreById;

internal sealed class GetStoreByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetStoreByIdQuery, ErrorOr<StoreModel>>
{
    public async Task<ErrorOr<StoreModel>> Handle(
        GetStoreByIdQuery request,
        CancellationToken cancellationToken)
    {
        var store = await db.Stores
            .AsNoTracking()
            .Where(s => s.Id == request.Id)
            .Select(s => new StoreModel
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
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (store is null)
            return DomainErrors.Store.NotFound;

        return store;
    }
}
