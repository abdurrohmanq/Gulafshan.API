using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Products.Common;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.UpdateProduct;

internal sealed class UpdateProductCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext,
    IProductAttributeValidator attributeValidator)
    : IRequestHandler<UpdateProductCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .Include(p => p.CareGuide)
            .Include(p => p.Variants.Where(v => v.IsDefault))
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
            return DomainErrors.Product.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != product.StoreId)
            return DomainErrors.Product.Forbidden;

        var slugTaken = await db.Products
            .AnyAsync(p => p.Slug == request.Slug && p.Id != request.Id, cancellationToken);

        if (slugTaken)
            return DomainErrors.Product.SlugAlreadyExists;

        var categoryValidation = await ValidateCategoryAsync(request, product, cancellationToken);
        if (categoryValidation.IsError)
            return categoryValidation.Errors;

        // Attributes == null → tegmaymiz (mavjudini saqlaymiz); [] → tozalaymiz; ro'yxat → almashtiramiz.
        if (request.Attributes is not null)
        {
            var attributeValidation = await attributeValidator.ValidateAsync(
                request.CategoryId, request.Attributes, cancellationToken);
            if (attributeValidation.IsError)
                return attributeValidation.Errors;
        }

        product.Update(
            request.CategoryId,
            request.Name,
            request.Slug,
            request.Description,
            request.ShortDescription);

        ApplyPricing(product, request.Pricing);
        ApplyCareGuide(product, request.CareGuide);

        if (request.Attributes is not null)
            await ReplaceAttributeValuesAsync(product.Id, request.Attributes, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }

    private async Task ReplaceAttributeValuesAsync(
        Guid productId,
        IReadOnlyList<ProductAttributeData> attributes,
        CancellationToken cancellationToken)
    {
        // Eski qiymatlarni o'chirib, yangilarini qo'shamiz (bitta SaveChanges tranzaksiyasida).
        var existing = await db.ProductAttributeValues
            .Where(v => v.ProductId == productId)
            .ToListAsync(cancellationToken);

        db.ProductAttributeValues.RemoveRange(existing);

        foreach (var attribute in attributes)
            db.ProductAttributeValues.Add(
                ProductAttributeValue.Create(productId, attribute.AttributeId, attribute.Value));
    }

    private async Task<ErrorOr<Success>> ValidateCategoryAsync(
        UpdateProductCommand request,
        Product product,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories
            .AsNoTracking()
            .Where(c => c.Id == request.CategoryId)
            .Select(c => new { c.IsActive, c.RequiresCareGuide })
            .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            return DomainErrors.Category.NotFound;

        if (request.CategoryId != product.CategoryId && !category.IsActive)
            return DomainErrors.Category.NotActive;

        if (category.RequiresCareGuide && request.CareGuide is null && product.CareGuide is null)
            return DomainErrors.Product.CareGuideRequired;

        return Result.Success;
    }

    private void ApplyPricing(Product product, ProductPricingData pricing)
    {
        var defaultVariant = product.Variants.FirstOrDefault(v => v.IsDefault);

        if (defaultVariant is null)
        {
            db.ProductVariants.Add(ProductVariant.CreateDefault(
                product.Id, pricing.Sku, pricing.Price, pricing.CompareAtPrice,
                pricing.StockQuantity, pricing.PotSize, pricing.HeightCm, pricing.AgeMonths));
            return;
        }

        defaultVariant.Update(
            pricing.Price, pricing.CompareAtPrice, pricing.StockQuantity,
            pricing.PotSize, pricing.HeightCm, pricing.AgeMonths);
    }

    private void ApplyCareGuide(Product product, CareGuideData? data)
    {
        if (data is null)
            return;

        if (product.CareGuide is null)
        {
            db.CareGuides.Add(CareGuide.Create(
                product.Id, data.Watering, data.LightNeed, data.Humidity,
                data.Difficulty, data.Toxicity, data.TemperatureRange,
                data.SoilType, data.AdditionalNotes));
            return;
        }

        product.CareGuide.Update(
            data.Watering, data.LightNeed, data.Humidity, data.Difficulty,
            data.Toxicity, data.TemperatureRange, data.SoilType, data.AdditionalNotes);
    }
}
