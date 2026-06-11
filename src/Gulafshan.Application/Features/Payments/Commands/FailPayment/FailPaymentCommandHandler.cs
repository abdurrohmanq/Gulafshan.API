using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payments.Commands.FailPayment;

internal sealed class FailPaymentCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<FailPaymentCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        FailPaymentCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var payment = await db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);

        if (payment is null)
            return DomainErrors.Payment.NotFound;

        if (payment.Status != PaymentStatus.Pending)
            return DomainErrors.Payment.AlreadyProcessed;

        payment.MarkFailed(request.Reason);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
