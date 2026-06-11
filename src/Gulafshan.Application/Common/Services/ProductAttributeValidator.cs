using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Features.Products.Common;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;

namespace Gulafshan.Application.Common.Services;

internal sealed class ProductAttributeValidator(ICategoryAttributeResolver resolver)
    : IProductAttributeValidator
{
    public async Task<ErrorOr<Success>> ValidateAsync(
        Guid categoryId,
        IReadOnlyList<ProductAttributeData> values,
        CancellationToken cancellationToken)
    {
        var attributes = await resolver.GetInheritedAttributesAsync(categoryId, cancellationToken);
        var attributeById = attributes.ToDictionary(a => a.Id);

        foreach (var value in values)
        {
            if (!attributeById.TryGetValue(value.AttributeId, out var attribute))
                return DomainErrors.CategoryAttribute.NotInCategory;

            if (!IsValueValid(attribute, value.Value))
                return DomainErrors.CategoryAttribute.InvalidValue;
        }

        // Majburiy atributlar to'ldirilganini tekshiramiz.
        var providedIds = values.Select(v => v.AttributeId).ToHashSet();
        var missingRequired = attributes.Any(a => a.IsRequired && !providedIds.Contains(a.Id));
        if (missingRequired)
            return DomainErrors.CategoryAttribute.RequiredValueMissing;

        return Result.Success;
    }

    private static bool IsValueValid(CategoryAttribute attribute, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return attribute.Type switch
        {
            AttributeType.Select => attribute.Options.Contains(value),
            AttributeType.Boolean => bool.TryParse(value, out _),
            AttributeType.Number => decimal.TryParse(value, out _),
            AttributeType.Text => true,
            _ => false
        };
    }
}
