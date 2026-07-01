using ErrorOr;
using Gulafshan.Application.Features.Refunds.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Queries.GetMyRefunds;

public sealed record GetMyRefundsQuery : IRequest<ErrorOr<IReadOnlyList<RefundModel>>>;
