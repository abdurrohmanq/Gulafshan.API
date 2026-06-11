using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payments.Commands.FailPayment;

/// <summary>To'lovni muvaffaqiyatsiz deb belgilaydi (gateway callback yoki admin).</summary>
public sealed record FailPaymentCommand(
    Guid PaymentId,
    string Reason) : IRequest<ErrorOr<Updated>>;
