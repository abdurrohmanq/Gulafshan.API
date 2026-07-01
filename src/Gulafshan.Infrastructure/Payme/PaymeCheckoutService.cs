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
            .Where(p => p.OrderId == orderId
                     && p.Method == PaymentMethod.Payme
                     && p.Type == PaymentType.Payment
                     && p.Status == PaymentStatus.Pending)
            .Select(p => new { p.Id, p.Amount, OrderStatus = p.Order.Status })
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (payment is null)
            return DomainErrors.Payme.PaymentNotFound;

        if (payment.OrderStatus is OrderStatus.Delivered or OrderStatus.Cancelled)
            return DomainErrors.Payme.OrderNotPayable;

        var amountTiyin = PaymeAmount.ToTiyin(payment.Amount);
        var lang = string.IsNullOrWhiteSpace(language) ? "ru" : language;

        // To'lovdan keyin mijoz shu buyurtma sahifasiga qaytadi (holat server-callback bilan yangilanadi).
        var returnUrl = $"{_settings.ReturnUrl.TrimEnd('/')}/{orderId}";

        // Payme checkout parametrlari: m=kassa;ac.payment_id=to'lov;a=summa(tiyin);c=qaytish;l=til
        var parameters = $"m={_settings.MerchantId};ac.payment_id={payment.Id};a={amountTiyin};c={returnUrl};l={lang}";
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(parameters));
        var baseUrl = (_settings.CheckoutBaseUrl ?? "https://checkout.test.paycom.uz").TrimEnd('/');

        return $"{baseUrl}/{Uri.EscapeDataString(base64)}";
    }
}
