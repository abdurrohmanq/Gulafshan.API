using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Orders.Commands.CancelOrder;
using Gulafshan.Application.Features.Orders.Commands.PlaceOrder;
using Gulafshan.Application.Features.Orders.Commands.UpdateOrderItemStatus;
using Gulafshan.Application.Features.Orders.Queries.GetAllOrders;
using Gulafshan.Application.Features.Orders.Queries.GetMyOrders;
using Gulafshan.Application.Features.Orders.Queries.GetOrderById;
using Gulafshan.Application.Features.Orders.Queries.GetStoreOrderItems;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Domain.Enums;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Orders;

internal sealed class PlaceOrderEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/orders", async (
            PlaceOrderCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/orders/{result.Value}", result.Value);
        })
        .WithName("PlaceOrder")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetAllOrdersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Admin — barcha buyurtmalar (handler IsAdmin tekshiradi).
        app.MapPost("/api/v1/orders/admin/list", async (
            GetAllOrdersQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetAllOrders")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces<PagedList<AdminOrderModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetMyOrdersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/orders/list", async (
            GetMyOrdersQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMyOrders")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces<PagedList<OrderSummaryModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetOrderByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/orders/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetOrderByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetOrderById")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces<OrderDetailsModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class CancelOrderEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/orders/{id:guid}/cancel", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new CancelOrderCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("CancelOrder")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetStoreOrderItemsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/orders/store-items/list", async (
            GetStoreOrderItemsQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetStoreOrderItems")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces<PagedList<StoreOrderItemModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class UpdateOrderItemStatusEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/orders/items/{itemId:guid}/status", async (
            Guid itemId,
            UpdateOrderItemStatusRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateOrderItemStatusCommand(
                itemId, request.TargetStatus, request.TrackingNumber);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateOrderItemStatus")
        .WithTags("Orders")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record UpdateOrderItemStatusRequest(
    OrderItemStatus TargetStatus,
    string? TrackingNumber);
