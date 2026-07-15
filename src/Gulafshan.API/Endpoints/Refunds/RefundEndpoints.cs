using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Refunds.Commands.ApproveRefund;
using Gulafshan.Application.Features.Refunds.Commands.ConfirmRefundReceived;
using Gulafshan.Application.Features.Refunds.Commands.CreateRefundRequest;
using Gulafshan.Application.Features.Refunds.Commands.RejectRefund;
using Gulafshan.Application.Features.Refunds.Commands.UploadRefundMedia;
using Gulafshan.Application.Features.Refunds.Queries.GetMyRefunds;
using Gulafshan.Application.Features.Refunds.Queries.GetRefunds;
using MediatR;

namespace Gulafshan.API.Endpoints.Refunds;

internal sealed class CreateRefundEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/refunds", async (
            CreateRefundRequestCommand command, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/refunds/{result.Value}", result.Value);
        })
        .WithName("CreateRefund").WithTags("Refunds")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class UploadRefundMediaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/refunds/{id:guid}/media", async (
            Guid id, IFormFile file, ISender sender, CancellationToken ct) =>
        {
            using var stream = file.OpenReadStream();
            var command = new UploadRefundMediaCommand(id, stream, file.FileName, file.ContentType, file.Length);
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/refunds/{id}/media/{result.Value}", result.Value);
        })
        .WithName("UploadRefundMedia").WithTags("Refunds")
        .RequireAuthorization()
        .DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data")
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetMyRefundsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/refunds/mine", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMyRefundsQuery(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetMyRefunds").WithTags("Refunds")
        .RequireAuthorization();
    }
}

internal sealed class GetRefundsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/refunds", async (int? status, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetRefundsQuery(status), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetRefunds").WithTags("Refunds")
        .RequireAuthorization();
    }
}

internal sealed class ApproveRefundEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/refunds/{id:guid}/approve", async (
            Guid id, ReviewRefundRequest? body, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new ApproveRefundCommand(id, body?.Note), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("ApproveRefund").WithTags("Refunds")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class ConfirmRefundReceivedEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Seller/admin qaytarilgan mahsulotni qabul qildi → pul mijozga qaytariladi (reverse).
        app.MapPut("/api/v1/refunds/{id:guid}/received", async (
            Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new ConfirmRefundReceivedCommand(id), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("ConfirmRefundReceived").WithTags("Refunds")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class RejectRefundEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/refunds/{id:guid}/reject", async (
            Guid id, ReviewRefundRequest body, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new RejectRefundCommand(id, body.Note ?? string.Empty), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("RejectRefund").WithTags("Refunds")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record ReviewRefundRequest(string? Note);
