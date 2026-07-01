using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Commands.ApproveRefund;

public sealed record ApproveRefundCommand(Guid RefundRequestId, string? Note) : IRequest<ErrorOr<Success>>;
