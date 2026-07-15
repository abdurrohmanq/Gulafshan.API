using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payments.Commands.SimulatePayment;

internal sealed class SimulatePaymentCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    ICustomerContext customerContext,
    IPaymentConfirmationService confirmation)
    : IRequestHandler<SimulatePaymentCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        SimulatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var payment = await db.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(
                p => p.OrderId == request.OrderId && p.Status == PaymentStatus.Pending,
                cancellationToken);

        if (payment is null)
            return DomainErrors.Payment.NotFound;

        // Order egasi (yoki admin) o'z buyurtmasini "to'lashi" mumkin.

        if (!workContext.IsAdmin)
        {
            var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
            if (payment.Order.CustomerId != customerId)
                return DomainErrors.Order.Forbidden;
        }

        // Haqiqiy Payme callback bilan bir xil yo'l: to'lov → Paid, order → Confirmed, seller daromadi.
        await confirmation.ConfirmAsync(payment, $"SIMULATED-{Guid.NewGuid():N}"[..21], cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        // To'langan buyurtma endi sellerga boradi (bildirishnoma).
        await confirmation.NotifyNewOrderAsync(payment.OrderId, cancellationToken);

        return Result.Updated;
    }
}
