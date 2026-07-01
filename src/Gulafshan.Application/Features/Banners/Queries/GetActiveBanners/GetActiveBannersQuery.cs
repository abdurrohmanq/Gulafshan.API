using ErrorOr;
using Gulafshan.Application.Features.Banners.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Banners.Queries.GetActiveBanners;

/// <summary>Bosh sahifa uchun faol bannerlar (rasm bor), tartib bo'yicha.</summary>
public sealed record GetActiveBannersQuery : IRequest<ErrorOr<IReadOnlyList<ActiveBannerModel>>>;
