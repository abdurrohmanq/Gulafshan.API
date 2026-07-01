using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Payouts.Commands.FailPayout;

/// <summary>Payout muvaffaqiyatsiz — daromadlar yana Available ga qaytadi.</summary>
public sealed record FailPayoutCommand(Guid PayoutId, string Reason) : IRequest<ErrorOr<Success>>;
