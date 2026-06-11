using ErrorOr;
using Gulafshan.Application.Features.Products.Common;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Slug,
    string Description,
    string ShortDescription,
    ProductPricingData Pricing,
    CareGuideData? CareGuide,
    IReadOnlyList<ProductAttributeData>? Attributes = null) : IRequest<ErrorOr<Updated>>;
