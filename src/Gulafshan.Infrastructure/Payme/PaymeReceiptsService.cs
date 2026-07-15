using System.Net.Http.Json;
using System.Text.Json;
using ErrorOr;
using Gulafshan.Application.Common.Payme;
using Gulafshan.Domain.Errors;
using Gulafshan.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gulafshan.Infrastructure.Payme;

/// <summary>
/// Payme Kassa (Receipts) API mijozi. JSON-RPC POST → <c>{CheckoutBaseUrl}/api</c>,
/// autentifikatsiya <c>X-Auth: {MerchantId}:{CashboxKey}</c>. Real pul harakati shu yerda.
/// Payme kassa hisobi ulanmaguncha CashboxKey bo'sh — <see cref="IsConfigured"/> false.
/// </summary>
internal sealed class PaymeReceiptsService(
    IHttpClientFactory httpClientFactory,
    IOptions<PaymeSettings> options,
    ILogger<PaymeReceiptsService> logger)
    : IPaymeReceiptsService
{
    private readonly PaymeSettings _settings = options.Value;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_settings.CashboxKey) && !string.IsNullOrWhiteSpace(_settings.MerchantId);

    public async Task<ErrorOr<string>> CreateReceiptAsync(Guid paymentId, long amountTiyin, CancellationToken cancellationToken)
    {
        var call = await CallAsync("receipts.create", new
        {
            amount = amountTiyin,
            account = new Dictionary<string, string> { ["payment_id"] = paymentId.ToString() }
        }, cancellationToken);

        if (call.IsError)
            return call.Errors;

        // result.receipt._id
        if (call.Value.TryGetProperty("receipt", out var receipt)
            && receipt.TryGetProperty("_id", out var idElement)
            && idElement.GetString() is { Length: > 0 } id)
        {
            return id;
        }

        logger.LogError("Payme receipts.create javobida _id topilmadi (Payment {PaymentId})", paymentId);
        return DomainErrors.Payment.ProviderError;
    }

    public async Task<ErrorOr<Success>> CancelReceiptAsync(string receiptId, CancellationToken cancellationToken)
    {
        var call = await CallAsync("receipts.cancel", new { id = receiptId }, cancellationToken);
        return call.IsError ? call.Errors : Result.Success;
    }

    private async Task<ErrorOr<JsonElement>> CallAsync(string method, object parameters, CancellationToken cancellationToken)
    {
        if (!IsConfigured)
            return DomainErrors.Payment.ProviderNotConfigured;

        var url = $"{_settings.CheckoutBaseUrl.TrimEnd('/')}/api";
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(new { id = 1, method, @params = parameters })
        };
        request.Headers.Add("X-Auth", $"{_settings.MerchantId}:{_settings.CashboxKey}");

        try
        {
            var client = httpClientFactory.CreateClient();
            using var response = await client.SendAsync(request, cancellationToken);
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var error))
            {
                var message = error.TryGetProperty("message", out var m) ? m.ToString() : "unknown";
                logger.LogWarning("Payme {Method} xatosi: {Message}", method, message);
                return DomainErrors.Payment.ProviderError;
            }

            if (root.TryGetProperty("result", out var result))
                return result.Clone();

            return DomainErrors.Payment.ProviderError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Payme {Method} so'rovi muvaffaqiyatsiz", method);
            return DomainErrors.Payment.ProviderError;
        }
    }
}
