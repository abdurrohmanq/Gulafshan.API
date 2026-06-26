using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Sellers.Commands.ApproveSeller;
using Gulafshan.Application.Features.Sellers.Commands.CreateSeller;
using Gulafshan.Application.Features.Sellers.Commands.DeleteSeller;
using Gulafshan.Application.Features.Sellers.Commands.RejectSeller;
using Gulafshan.Application.Features.Sellers.Commands.UpdateSeller;
using Gulafshan.Application.Features.Sellers.Queries.GetMySellerStatus;
using Gulafshan.Application.Features.Sellers.Queries.GetSellerById;
using Gulafshan.Application.Features.Sellers.Queries.GetSellerIdsByUserId;
using Gulafshan.Application.Features.Sellers.Queries.GetSellers;
using Gulafshan.Application.Features.Sellers.Queries.Models;
using Gulafshan.Domain.Enums;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Sellers;

internal sealed class CreateSellerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/sellers", async (
            CreateSellerCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/sellers/{result.Value}", result.Value);
        })
        .WithName("CreateSeller")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetSellerByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/sellers/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetSellerByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetSellerById")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces<GetSellerByIdQuery>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetSellersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/sellers/list", async (
            GetSellersQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetSellers")
        .WithTags("Sellers")
        // Faqat admin — SellerModel passport/bank kartasi kabi maxfiy PII'ni o'z ichiga oladi.
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces<PagedList<SellerModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class UpdateSellerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/sellers/{id:guid}", async (
            Guid id,
            UpdateSellerRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateSellerCommand(
                id,
                request.FirstName, request.LastName, request.MiddleName,
                request.DateOfBirth, request.Gender,
                request.Phone, request.SecondaryPhone, request.TelegramUsername,
                request.PassportSeries, request.PassportNumber, request.Pinfl,
                request.BankName, request.BankCardNumber, request.BankCardHolderName);

            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateSeller")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class DeleteSellerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/sellers/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteSellerCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteSeller")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetSellerIdsByUserIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/sellers/user/{userId:guid}", async (
            Guid userId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetSellerIdsByUserIdQuery(userId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(new SellerIdsResponse(result.Value.SellerId, result.Value.StoreId));
        })
        .WithName("GetSellerIdsByUserId")
        .WithTags("Sellers")
        .AllowAnonymous()
        .Produces<SellerIdsResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetMySellerStatusEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/sellers/me", async (
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMySellerStatusQuery(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMySellerStatus")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces<MySellerStatusModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class ApproveSellerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/sellers/{id:guid}/approve", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new ApproveSellerCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("ApproveSeller")
        .WithTags("Sellers")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class RejectSellerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/sellers/{id:guid}/reject", async (
            Guid id,
            RejectSellerRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new RejectSellerCommand(id, request.Reason), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("RejectSeller")
        .WithTags("Sellers")
        .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"))
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed record SellerIdsResponse(Guid SellerId, Guid StoreId);

internal sealed record RejectSellerRequest(string Reason);

internal sealed record UpdateSellerRequest(
    string FirstName,
    string LastName,
    string? MiddleName,
    DateOnly? DateOfBirth,
    Gender? Gender,
    string Phone,
    string? SecondaryPhone,
    string? TelegramUsername,
    string? PassportSeries,
    string? PassportNumber,
    string? Pinfl,
    string? BankName,
    string? BankCardNumber,
    string? BankCardHolderName);
