using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payouts.Queries.GetPendingPayouts;

public sealed record GetPendingPayoutsQuery : IRequest<ErrorOr<IReadOnlyList<PendingPayoutModel>>>;
