using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Geo.Queries.GetRegions;

internal sealed class GetRegionsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetRegionsQuery, ErrorOr<IReadOnlyList<RegionModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<RegionModel>>> Handle(
        GetRegionsQuery request,
        CancellationToken cancellationToken)
    {
        var regions = await db.Regions
            .AsNoTracking()
            .Where(r => r.CountryId == request.CountryId)
            .OrderBy(r => r.Name)
            .Select(r => new RegionModel
            {
                Id = r.Id,
                CountryId = r.CountryId,
                Name = r.Name,
                NameRu = r.NameRu,
                NameEn = r.NameEn,
                NameKa = r.NameKa,
                Code = r.Code
            })
            .ToListAsync(cancellationToken);

        return regions;
    }
}
