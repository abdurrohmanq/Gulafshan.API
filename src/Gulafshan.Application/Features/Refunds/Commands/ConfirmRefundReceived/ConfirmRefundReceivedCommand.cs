using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Commands.ConfirmRefundReceived;

/// <summary>
/// Seller (yoki admin) qaytarilgan mahsulotni qabul qildi → pul mijozga qaytariladi (reverse).
/// Faqat tasdiqlangan (Approved) refund uchun. Earning reverse + provider refund + MarkRefunded.
/// </summary>
public sealed record ConfirmRefundReceivedCommand(Guid RefundRequestId) : IRequest<ErrorOr<Success>>;
