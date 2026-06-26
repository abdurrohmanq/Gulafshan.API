using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Payments.Commands.ConfirmPayment;
using Gulafshan.Application.Features.Payments.Commands.FailPayment;
using Gulafshan.Application.Features.Payments.Queries.GetAllPayments;
using Gulafshan.Application.Features.Payments.Queries.GetOrderPayments;
using Gulafshan.Application.Features.Payments.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Payments;

internal sealed class GetAllPaymentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Admin — barcha to'lovlar (handler IsAdmin tekshiradi).
        app.MapPost("/api/v1/payments/admin/list", async (
            GetAllPaymentsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetAllPayments")
        .WithTags("Payments")
        .RequireAuthorization()
        .Produces<PagedList<AdminPaymentModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetOrderPaymentsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/orders/{orderId:guid}/payments", async (
            Guid orderId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetOrderPaymentsQuery(orderId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetOrderPayments")
        .WithTags("Payments")
        .RequireAuthorization()
        .Produces<IReadOnlyList<PaymentModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class ConfirmPaymentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/payments/{paymentId:guid}/confirm", async (
            Guid paymentId,
            ConfirmPaymentRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(
                new ConfirmPaymentCommand(paymentId, request.ExternalTransactionId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("ConfirmPayment")
        .WithTags("Payments")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class FailPaymentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/payments/{paymentId:guid}/fail", async (
            Guid paymentId,
            FailPaymentRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(
                new FailPaymentCommand(paymentId, request.Reason), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("FailPayment")
        .WithTags("Payments")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record ConfirmPaymentRequest(string? ExternalTransactionId);
internal sealed record FailPaymentRequest(string Reason);
