using ErrorOr;
using Gulafshan.Application.Features.CategoryAttributes.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.CategoryAttributes.Queries.GetCategoryAttributes;

/// <summary>
/// Kategoriyaning (va ota-toifalarining) atributlari — meros bilan. Filtr paneli
/// va mahsulot qo'shish formasi uchun. Public.
/// </summary>
public sealed record GetCategoryAttributesQuery(Guid CategoryId)
    : IRequest<ErrorOr<IReadOnlyList<CategoryAttributeModel>>>;
