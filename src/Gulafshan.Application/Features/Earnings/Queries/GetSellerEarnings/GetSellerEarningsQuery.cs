using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Earnings.Queries.GetSellerEarnings;

public sealed record GetSellerEarningsQuery(int Page = 1, int PageSize = 20)
    : IRequest<ErrorOr<IReadOnlyList<SellerEarningModel>>>;
