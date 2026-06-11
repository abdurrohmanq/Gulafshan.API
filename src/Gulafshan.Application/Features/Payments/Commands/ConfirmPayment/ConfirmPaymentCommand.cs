using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payments.Commands.ConfirmPayment;

/// <summary>
/// To'lovni muvaffaqiyatli deb belgilaydi va buyurtmani tasdiqlaydi (Confirmed).
/// To'lov tizimi callback'i yoki admin tomonidan chaqiriladi.
/// </summary>
public sealed record ConfirmPaymentCommand(
    Guid PaymentId,
    string? ExternalTransactionId) : IRequest<ErrorOr<Updated>>;
