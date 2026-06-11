using ErrorOr;
using Gulafshan.Application.Features.Payments.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Payments.Queries.GetOrderPayments;

public sealed record GetOrderPaymentsQuery(Guid OrderId)
    : IRequest<ErrorOr<IReadOnlyList<PaymentModel>>>;
