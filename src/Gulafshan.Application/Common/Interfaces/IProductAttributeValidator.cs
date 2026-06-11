using ErrorOr;
using Gulafshan.Application.Features.Products.Common;

namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Mahsulot atribut qiymatlarini kategoriyaning (meros bilan) ta'riflangan atributlariga
/// nisbatan tekshiradi: har qiymat tegishli atributga va uning turiga/variantlariga mos,
/// barcha majburiy atributlar to'ldirilgan.
/// </summary>
public interface IProductAttributeValidator
{
    Task<ErrorOr<Success>> ValidateAsync(
        Guid categoryId,
        IReadOnlyList<ProductAttributeData> values,
        CancellationToken cancellationToken);
}
