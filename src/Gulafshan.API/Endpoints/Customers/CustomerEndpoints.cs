using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Customers.Commands.CreateCustomer;
using Gulafshan.Application.Features.Customers.Commands.CreateCustomerAddress;
using Gulafshan.Application.Features.Customers.Commands.DeleteCustomer;
using Gulafshan.Application.Features.Customers.Commands.UpdateCustomer;
using Gulafshan.Application.Features.Customers.Queries.GetCustomerById;
using Gulafshan.Application.Features.Customers.Queries.GetCustomerIdByUserId;
using Gulafshan.Application.Features.Customers.Queries.GetCustomers;
using Gulafshan.Application.Features.Customers.Queries.GetMyAddresses;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Customers;

internal sealed class CreateCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/customers", async (
            CreateCustomerCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/customers/{result.Value}", result.Value);
        })
        .WithName("CreateCustomer")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetCustomerByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/customers/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCustomerByIdQuery(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCustomerById")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<GetCustomerByIdQuery>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetCustomersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/customers/list", async (
            GetCustomersQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCustomers")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<PagedList<CustomerModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class UpdateCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/customers/{id:guid}", async (
            Guid id,
            UpdateCustomerRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new UpdateCustomerCommand(id, request.FirstName, request.LastName, request.MiddleName);
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("UpdateCustomer")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class DeleteCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/customers/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteCustomerCommand(id), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("DeleteCustomer")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetCustomerIdByUserIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/customers/user/{userId:guid}", async (
            Guid userId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetCustomerIdByUserIdQuery(userId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetCustomerIdByUserId")
        .WithTags("Customers")
        .AllowAnonymous()
        .Produces<Guid>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetMyAddressesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/customers/addresses", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMyAddressesQuery(), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMyAddresses")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<IReadOnlyList<AddressModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class CreateCustomerAddressEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/customers/addresses", async (
            CreateCustomerAddressCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/customers/addresses/{result.Value}", result.Value);
        })
        .WithName("CreateCustomerAddress")
        .WithTags("Customers")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed record UpdateCustomerRequest(string FirstName, string LastName, string? MiddleName);
