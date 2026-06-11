using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Inquiries.Commands.MarkInquiryRead;
using Gulafshan.Application.Features.Inquiries.Commands.SendInquiryMessage;
using Gulafshan.Application.Features.Inquiries.Commands.StartInquiry;
using Gulafshan.Application.Features.Inquiries.Queries.GetInquiryById;
using Gulafshan.Application.Features.Inquiries.Queries.GetMyInquiries;
using Gulafshan.Application.Features.Inquiries.Queries.GetStoreInquiries;
using Gulafshan.Application.Features.Inquiries.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.API.Endpoints.Inquiries;

internal sealed class StartInquiryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/inquiries", async (
            StartInquiryCommand command,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(command, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/inquiries/{result.Value}", result.Value);
        })
        .WithName("StartInquiry")
        .WithTags("Inquiries")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class SendInquiryMessageEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/inquiries/{inquiryId:guid}/messages", async (
            Guid inquiryId,
            SendInquiryMessageRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SendInquiryMessageCommand(inquiryId, request.Content), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Created($"/api/v1/inquiries/{inquiryId}/messages/{result.Value}", result.Value);
        })
        .WithName("SendInquiryMessage")
        .WithTags("Inquiries")
        .RequireAuthorization()
        .Produces<Guid>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class MarkInquiryReadEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/inquiries/{inquiryId:guid}/read", async (
            Guid inquiryId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new MarkInquiryReadCommand(inquiryId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.NoContent();
        })
        .WithName("MarkInquiryRead")
        .WithTags("Inquiries")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetInquiryByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/inquiries/{inquiryId:guid}", async (
            Guid inquiryId,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new GetInquiryByIdQuery(inquiryId), ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetInquiryById")
        .WithTags("Inquiries")
        .RequireAuthorization()
        .Produces<InquiryDetailsModel>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}

internal sealed class GetMyInquiriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/inquiries/my/list", async (
            GetMyInquiriesQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetMyInquiries")
        .WithTags("Inquiries")
        .RequireAuthorization()
        .Produces<PagedList<InquirySummaryModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed class GetStoreInquiriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/inquiries/store/list", async (
            GetStoreInquiriesQuery query,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(query, ct);
            return result.IsError
                ? result.Errors.ToProblemDetails()
                : Results.Ok(result.Value);
        })
        .WithName("GetStoreInquiries")
        .WithTags("Inquiries")
        .RequireAuthorization()
        .Produces<PagedList<InquirySummaryModel>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}

internal sealed record SendInquiryMessageRequest(string Content);
