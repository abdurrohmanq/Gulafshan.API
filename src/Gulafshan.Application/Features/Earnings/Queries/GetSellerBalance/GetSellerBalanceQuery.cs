using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Earnings.Queries.GetSellerBalance;

public sealed record GetSellerBalanceQuery : IRequest<ErrorOr<SellerBalanceModel>>;
