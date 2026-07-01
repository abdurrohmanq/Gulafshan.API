using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Commands.RejectRefund;

public sealed record RejectRefundCommand(Guid RefundRequestId, string Note) : IRequest<ErrorOr<Success>>;
