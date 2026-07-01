using ErrorOr;
using Gulafshan.Application.Features.Refunds.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Queries.GetRefunds;

/// <summary>Seller (o'ziniki) yoki admin (barchasi) uchun refund so'rovlari. Ixtiyoriy status filtri.</summary>
public sealed record GetRefundsQuery(int? Status = null) : IRequest<ErrorOr<IReadOnlyList<RefundModel>>>;
