using ErrorOr;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellers;

public sealed record GetSellersQuery : FilteringRequest, IRequest<ErrorOr<PagedList<SellerModel>>>;
