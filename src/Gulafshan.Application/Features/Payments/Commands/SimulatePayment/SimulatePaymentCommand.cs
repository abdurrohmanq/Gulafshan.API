using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payments.Commands.SimulatePayment;

/// <summary>
/// DEV-only: buyurtmaning kutilayotgan to'lovini "to'langan" deb belgilaydi (Payme/Click callback'i
/// o'rniga). Haqiqiy to'lov shlyuzi ulanmaguncha order lifecycle'ni test qilish uchun. Order egasi
/// yoki admin chaqiradi; endpoint faqat Development'da ro'yxatga olinadi.
/// </summary>
public sealed record SimulatePaymentCommand(Guid OrderId) : IRequest<ErrorOr<Updated>>;
