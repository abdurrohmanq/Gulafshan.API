using ErrorOr;
using Gulafshan.Application.Features.Banners.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Banners.Queries.GetBanners;

/// <summary>Admin — barcha bannerlar (faol/nofaol), tartib bo'yicha.</summary>
public sealed record GetBannersQuery : IRequest<ErrorOr<IReadOnlyList<BannerModel>>>;
