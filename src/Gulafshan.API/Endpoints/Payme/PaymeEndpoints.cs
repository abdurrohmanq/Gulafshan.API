using Gulafshan.API.Extensions;
using Gulafshan.Application.Common.Payme;

namespace Gulafshan.API.Endpoints.Payme;

/// <summary>
/// GET /api/v1/payme/checkout/{orderId} — Payme to'lov sahifasi URL'ini beradi (mijoz yo'naltiriladi).
/// </summary>
internal sealed class PaymeCheckoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/payme/checkout/{orderId:guid}", async (
            Guid orderId, IPaymeCheckoutService checkout, CancellationToken ct, string language = "ru") =>
        {
            var result = await checkout.GenerateCheckoutUrlAsync(orderId, language, ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(new { url = result.Value });
        })
        .WithName("PaymeCheckout").WithTags("Payme")
        .RequireAuthorization();
    }
}

/// <summary>
/// POST /api/v1/payme/merchant — Payme JSON-RPC callback'lari (Basic auth Paycom:MerchantKey).
/// Har doim HTTP 200 + jsonrpc javob qaytaradi.
/// </summary>
internal sealed class PaymeMerchantEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/payme/merchant", async (
            PaymeMerchantRequest request, HttpRequest http, IPaymeMerchantService merchant, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Method))
                return Results.Json(merchant.ParseError(request));

            if (!merchant.IsAuthorized(http.Headers.Authorization.ToString()))
                return Results.Json(merchant.AuthorizationFailed(request));

            var response = await merchant.HandleAsync(request, ct);
            return Results.Json(response);
        })
        .WithName("PaymeMerchant").WithTags("Payme")
        .AllowAnonymous();
    }
}
