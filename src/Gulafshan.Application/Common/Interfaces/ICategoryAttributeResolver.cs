using Gulafshan.Domain.Entities;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Kategoriya atributlarini ierarxiya bo'ylab hal qiladi: berilgan kategoriya +
/// uning barcha ota-toifalarida ta'riflangan atributlar (meros). GetCategoryAttributes
/// (filtr paneli) va mahsulot qiymatlarini validatsiya qilishda ishlatiladi.
/// </summary>
public interface ICategoryAttributeResolver
{
    /// <summary>Kategoriya va barcha ota-bobolarining atributlari (SortOrder bo'yicha).</summary>
    Task<IReadOnlyList<CategoryAttribute>> GetInheritedAttributesAsync(
        Guid categoryId,
        CancellationToken cancellationToken);
}
