using ErrorOr;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Commands.CreateRefundRequest;

/// <summary>
/// Mijoz refund so'rovi (bitta OrderItem uchun). Faqat Held oynasida. Isbot media
/// alohida `POST /refunds/{id}/media` orqali yuklanadi (review/inquiry naqshi bilan bir xil).
/// </summary>
public sealed record CreateRefundRequestCommand(
    Guid OrderItemId,
    RefundReason Reason,
    string Description) : IRequest<ErrorOr<Guid>>;
