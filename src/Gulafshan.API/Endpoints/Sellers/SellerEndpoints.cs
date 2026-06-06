using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Sellers.Commands.CreateSeller;
using Gulafshan.Application.Features.Sellers.Commands.DeleteSeller;
using Gulafshan.Application.Features.Sellers.Commands.UpdateSeller;
using Gulafshan.Application.Features.Sellers.Queries.GetSellerById;
using Gulafshan.Application.Features.Sellers.Queries.GetSellers;
using Gulafshan.Domain.Enums;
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
                : Results.Created($"/api/v1/sellers/{result.Value.Id}", result.Value);
        })
        .WithName("CreateSeller")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces<CreateSellerCommand>(StatusCodes.Status201Created)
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
        app.MapGet("/api/v1/sellers", async (
            string? search,
            SellerStatus? status,
            int pageNumber,
            int pageSize,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetSellersQuery(search, status, pageNumber, pageSize), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetSellers")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces<GetSellersQuery>(StatusCodes.Status200OK)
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
                : Results.Ok(result.Value);
        })
        .WithName("UpdateSeller")
        .WithTags("Sellers")
        .RequireAuthorization()
        .Produces<UpdateSellerCommand>(StatusCodes.Status200OK)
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
