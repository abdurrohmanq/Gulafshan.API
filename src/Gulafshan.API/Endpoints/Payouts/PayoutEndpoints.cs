using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Payouts.Commands.CompletePayout;
using Gulafshan.Application.Features.Payouts.Commands.CreatePayout;
using Gulafshan.Application.Features.Payouts.Commands.FailPayout;
using Gulafshan.Application.Features.Payouts.Queries.GetPendingPayouts;
using MediatR;

namespace Gulafshan.API.Endpoints.Payouts;

internal sealed class GetPendingPayoutsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/admin/payouts/pending", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetPendingPayoutsQuery(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetPendingPayouts").WithTags("Payouts")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"));
    }
}

internal sealed class CreatePayoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/admin/payouts", async (
            CreatePayoutCommand command, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/admin/payouts/{result.Value}", result.Value);
        })
        .WithName("CreatePayout").WithTags("Payouts")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class CompletePayoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/admin/payouts/{id:guid}/complete", async (
            Guid id, CompletePayoutRequest body, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new CompletePayoutCommand(id, body.ReferenceNumber), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("CompletePayout").WithTags("Payouts")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed class FailPayoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/admin/payouts/{id:guid}/fail", async (
            Guid id, FailPayoutRequest body, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new FailPayoutCommand(id, body.Reason), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.NoContent();
        })
        .WithName("FailPayout").WithTags("Payouts")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}

internal sealed record CompletePayoutRequest(string ReferenceNumber);
internal sealed record FailPayoutRequest(string Reason);
