using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.AdjustVariantStock;

/// <summary>Variant stokini mutlaq qiymatga o'rnatadi (seller ombor boshqaruvi).</summary>
public sealed record AdjustVariantStockCommand(
    Guid VariantId,
    int Quantity) : IRequest<ErrorOr<Updated>>;
