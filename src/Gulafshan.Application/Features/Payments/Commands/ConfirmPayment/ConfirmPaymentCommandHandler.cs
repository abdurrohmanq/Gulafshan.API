using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payments.Commands.ConfirmPayment;

internal sealed class ConfirmPaymentCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IPaymentConfirmationService confirmation)
    : IRequestHandler<ConfirmPaymentCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        ConfirmPaymentCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var payment = await db.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);

        if (payment is null)
            return DomainErrors.Payment.NotFound;

        if (payment.Status != PaymentStatus.Pending)
            return DomainErrors.Payment.AlreadyProcessed;

        await confirmation.ConfirmAsync(payment, request.ExternalTransactionId ?? string.Empty, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        // DBS: to'langan buyurtma endi sellerga boradi.
        await confirmation.NotifyNewOrderAsync(payment.OrderId, cancellationToken);

        return Result.Updated;
    }
}
