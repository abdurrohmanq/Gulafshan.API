using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Payments.Commands.SimulatePayment;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Gulafshan.API.Endpoints.Dev;

/// <summary>
/// DEV-only test yordamchilari. Faqat Development muhitida ro'yxatga olinadi — production'da
/// endpoint umuman mavjud bo'lmaydi. Haqiqiy to'lov shlyuzi (Payme/Click) ulanmaguncha order
/// lifecycle'ni to'liq test qilish uchun.
/// </summary>
internal sealed class SimulatePaymentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var environment = app.ServiceProvider.GetRequiredService<IHostEnvironment>();
        if (!environment.IsDevelopment())
            return;

        // Buyurtmaning kutilayotgan to'lovini "to'langan" deb belgilaydi (Payme callback o'rniga).
        app.MapPost("/api/v1/dev/orders/{orderId:guid}/simulate-payment", async (
            Guid orderId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SimulatePaymentCommand(orderId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("SimulatePayment")
        .WithTags("Dev")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
