using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payouts.Commands.CreatePayout;

/// <summary>Admin bitta seller uchun payout yaratadi (barcha Available daromadlardan).</summary>
public sealed record CreatePayoutCommand(Guid SellerId) : IRequest<ErrorOr<Guid>>;
