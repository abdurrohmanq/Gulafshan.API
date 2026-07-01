using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payouts.Commands.FailPayout;

internal sealed class FailPayoutCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<FailPayoutCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        FailPayoutCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        // Earnings ni Include qilamiz — Fail() ularni Available ga qaytaradi (tracked).
        var payout = await db.Payouts
            .Include(p => p.Earnings)
            .FirstOrDefaultAsync(p => p.Id == request.PayoutId, cancellationToken);

        if (payout is null)
            return DomainErrors.Payout.NotFound;

        if (payout.Status != PayoutStatus.Pending)
            return DomainErrors.Payout.AlreadyProcessed;

        payout.Fail(request.Reason);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
