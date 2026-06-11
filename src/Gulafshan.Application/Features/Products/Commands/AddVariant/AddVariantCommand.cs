using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.AddVariant;

/// <summary>Mahsulotga qo'shimcha variant qo'shadi (masalan boshqa idish hajmi).</summary>
public sealed record AddVariantCommand(
    Guid ProductId,
    string? Sku,
    decimal Price,
    decimal? CompareAtPrice,
    int StockQuantity,
    string? PotSize,
    float? HeightCm,
    int? AgeMonths) : IRequest<ErrorOr<Guid>>;
