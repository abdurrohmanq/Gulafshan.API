using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Products.Common;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.CreateProduct;

internal sealed class CreateProductCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IProductAttributeValidator attributeValidator)
    : IRequestHandler<CreateProductCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var categoryValidation = await ValidateCategoryAsync(request, cancellationToken);
        if (categoryValidation.IsError)
            return categoryValidation.Errors;

        var attributes = request.Attributes ?? [];
        var attributeValidation = await attributeValidator.ValidateAsync(
            request.CategoryId, attributes, cancellationToken);
        if (attributeValidation.IsError)
            return attributeValidation.Errors;

        var slugTaken = await db.Products
            .AnyAsync(p => p.Slug == request.Slug, cancellationToken);

        if (slugTaken)
            return DomainErrors.Product.SlugAlreadyExists;

        var product = Product.Create(
            workContext.StoreId.Value,
            request.CategoryId,
            request.Name,
            request.Slug,
            request.Description,
            request.ShortDescription);

        db.Products.Add(product);
        db.ProductVariants.Add(CreateDefaultVariant(product.Id, request.Pricing));

        if (request.CareGuide is not null)
            db.CareGuides.Add(CreateCareGuide(product.Id, request.CareGuide));

        foreach (var attribute in attributes)
            db.ProductAttributeValues.Add(
                ProductAttributeValue.Create(product.Id, attribute.AttributeId, attribute.Value));

        await db.SaveChangesAsync(cancellationToken);

        return product.Id;
    }

    private async Task<ErrorOr<Success>> ValidateCategoryAsync(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories
            .AsNoTracking()
            .Where(c => c.Id == request.CategoryId)
            .Select(c => new { c.IsActive, c.RequiresCareGuide })
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            return DomainErrors.Category.NotFound;

        if (!category.IsActive)
            return DomainErrors.Category.NotActive;

        if (category.RequiresCareGuide && request.CareGuide is null)
            return DomainErrors.Product.CareGuideRequired;

        return Result.Success;
    }

    private static ProductVariant CreateDefaultVariant(Guid productId, ProductPricingData pricing)
        => ProductVariant.CreateDefault(
            productId,
            pricing.Sku,
            pricing.Price,
            pricing.CompareAtPrice,
            pricing.StockQuantity,
            pricing.PotSize,
            pricing.HeightCm,
            pricing.AgeMonths);

    private static CareGuide CreateCareGuide(Guid productId, CareGuideData data)
        => CareGuide.Create(
            productId,
            data.Watering,
            data.LightNeed,
            data.Humidity,
            data.Difficulty,
            data.Toxicity,
            data.TemperatureRange,
            data.SoilType,
            data.AdditionalNotes);
}
