using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Geo.Queries.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Geo.Queries.GetCountries;

internal sealed class GetCountriesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCountriesQuery, ErrorOr<IReadOnlyList<CountryModel>>>
{
    public async Task<ErrorOr<IReadOnlyList<CountryModel>>> Handle(
        GetCountriesQuery request,
        CancellationToken cancellationToken)
    {
        // Reference data — kichik, kam o'zgaradi. TODO: IMemoryCache bilan keshlash mumkin.
        var countries = await db.Countries
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CountryModel
            {
                Id = c.Id,
                Name = c.Name,
                NameRu = c.NameRu,
                NameEn = c.NameEn,
                NameKa = c.NameKa,
                Code = c.Code
            })
            .ToListAsync(cancellationToken);

        return countries;
    }
}
