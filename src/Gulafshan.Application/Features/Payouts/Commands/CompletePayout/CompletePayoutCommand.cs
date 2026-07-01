using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payouts.Commands.CompletePayout;

/// <summary>Admin bank o'tkazmasini amalga oshirgach payout'ni yopadi (referens raqami bilan).</summary>
public sealed record CompletePayoutCommand(Guid PayoutId, string ReferenceNumber) : IRequest<ErrorOr<Success>>;
