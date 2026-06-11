using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Geo.Queries.GetCities;

internal sealed class GetCitiesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCitiesQuery, ErrorOr<IReadOnlyList<CityModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<CityModel>>> Handle(
        GetCitiesQuery request,
        CancellationToken cancellationToken)
    {
        var cities = await db.Cities
            .AsNoTracking()
            .Where(c => c.RegionId == request.RegionId)
            .OrderBy(c => c.Name)
            .Select(c => new CityModel
            {
                Id = c.Id,
                RegionId = c.RegionId,
                Name = c.Name,
                NameRu = c.NameRu,
                NameEn = c.NameEn,
                NameKa = c.NameKa,
                Code = c.Code
            })
            .ToListAsync(cancellationToken);

        return cities;
    }
}
