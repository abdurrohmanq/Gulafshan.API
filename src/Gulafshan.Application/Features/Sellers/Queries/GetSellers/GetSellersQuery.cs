using ErrorOr;
using Gulafshan.Application.Common.Models;
using Gulafshan.Application.Features.Sellers.Common;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Queries.GetSellers;

public sealed record GetSellersQuery(
    string? Search,
    SellerStatus? Status,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<ErrorOr<PagedResult<SellerResponse>>>;
