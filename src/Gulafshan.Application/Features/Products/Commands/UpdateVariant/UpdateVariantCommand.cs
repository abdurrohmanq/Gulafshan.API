using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.UpdateVariant;

public sealed record UpdateVariantCommand(
    Guid VariantId,
    decimal Price,
    decimal? CompareAtPrice,
    int StockQuantity,
    string? PotSize,
    float? HeightCm,
    int? AgeMonths) : IRequest<ErrorOr<Updated>>;
