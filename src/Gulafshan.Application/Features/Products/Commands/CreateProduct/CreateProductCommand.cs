using ErrorOr;
using Gulafshan.Application.Features.Products.Common;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    Guid CategoryId,
    string Name,
    string Slug,
    string Description,
    string ShortDescription,
    ProductPricingData Pricing,
    CareGuideData? CareGuide,
    IReadOnlyList<ProductAttributeData>? Attributes = null) : IRequest<ErrorOr<Guid>>;
