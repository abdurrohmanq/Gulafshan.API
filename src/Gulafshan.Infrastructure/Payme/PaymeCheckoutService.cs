using System.Text;
using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Payme;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using Gulafshan.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Payme;

internal sealed class PaymeCheckoutService(
    IApplicationDbContext db,
    IPaymeReceiptsService receipts,
    IOptions<PaymeSettings> options)
    : IPaymeCheckoutService
{
    private readonly PaymeSettings _settings = options.Value;

    public async Task<ErrorOr<string>> GenerateCheckoutUrlAsync(
        Guid orderId, string language, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.MerchantId))
            return DomainErrors.Payme.NotConfigured;

        var payment = await db.Payments
            .Include(p => p.Order)
            .Where(p => p.OrderId == orderId
                     && p.Method == PaymentMethod.Payme
                     && p.Type == PaymentType.Payment
                     && p.Status == PaymentStatus.Pending)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (payment is null)
            return DomainErrors.Payme.PaymentNotFound;

        if (payment.Order.Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            return DomainErrors.Payme.OrderNotPayable;

        var amountTiyin = PaymeAmount.ToTiyin(payment.Amount);
        var baseUrl = (_settings.CheckoutBaseUrl ?? "https://checkout.test.paycom.uz").TrimEnd('/');

        // Kassa (Receipts) API sozlangan bo'lsa — chek yaratamiz. Chek id refundда (receipts.cancel) kerak.
        if (receipts.IsConfigured)
        {
            var receipt = await receipts.CreateReceiptAsync(payment.Id, amountTiyin, cancellationToken);
            if (receipt.IsError)
                return receipt.Errors;

            payment.AttachPaymeReceipt(receipt.Value);
            await db.SaveChangesAsync(cancellationToken);

            // Yaratilgan chekni to'lash sahifasi (hosted): {CheckoutBaseUrl}/{receiptId}.
            return $"{baseUrl}/{receipt.Value}";
        }

        // Kassa sozlanmagan — eski base64 checkout havolasi (dev/joriy). Bunda refund receipts.cancel qila olmaydi.
        var lang = string.IsNullOrWhiteSpace(language) ? "ru" : language;
        var returnUrl = $"{_settings.ReturnUrl.TrimEnd('/')}/{orderId}";
        var parameters = $"m={_settings.MerchantId};ac.payment_id={payment.Id};a={amountTiyin};c={returnUrl};l={lang}";
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(parameters));

        return $"{baseUrl}/{Uri.EscapeDataString(base64)}";
    }
}
