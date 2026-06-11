using ErrorOr;
using Gulafshan.Application.Features.Cart.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Cart.Queries.PreviewCart;

/// <summary>
/// Variant ID'lari bo'yicha narx/stok ma'lumotini qaytaradi — mehmon savatini (localStorage)
/// render qilish uchun. Public (autentifikatsiya talab qilinmaydi).
/// </summary>
public sealed record PreviewCartQuery(IReadOnlyList<Guid> VariantIds)
    : IRequest<ErrorOr<IReadOnlyList<CartItemPreviewModel>>>;
