using Gulafshan.API.Extensions;
using Gulafshan.Application.Features.Earnings.Queries.GetSellerBalance;
using Gulafshan.Application.Features.Earnings.Queries.GetSellerEarnings;
using MediatR;

namespace Gulafshan.API.Endpoints.Earnings;

internal sealed class GetSellerBalanceEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/seller/balance", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetSellerBalanceQuery(), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetSellerBalance").WithTags("Earnings")
        .RequireAuthorization();
    }
}

internal sealed class GetSellerEarningsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/seller/earnings", async (
            int? page, int? pageSize, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetSellerEarningsQuery(page ?? 1, pageSize ?? 20), ct);
            return result.IsError ? result.Errors.ToProblemDetails() : Results.Ok(result.Value);
        })
        .WithName("GetSellerEarnings").WithTags("Earnings")
        .RequireAuthorization();
    }
}
