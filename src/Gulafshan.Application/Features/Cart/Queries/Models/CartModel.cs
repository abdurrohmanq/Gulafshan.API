namespace Gulafshan.Application.Features.Cart.Queries.Models;

/// <summary>
/// Foydalanuvchining savati — qatorlar va umumiy yig'indi. Joriy mijozning yagona
/// aggregati bo'lgani uchun sahifalanmaydi.
/// </summary>
public sealed record CartModel
{
    public IReadOnlyList<CartItemModel> Items { get; init; } = [];

    /// <summary>Savatdagi turli qatorlar soni.</summary>
    public int LineCount { get; init; }

    /// <summary>Barcha qatorlardagi mahsulotlarning umumiy soni.</summary>
    public int TotalQuantity { get; init; }

    public decimal Subtotal { get; init; }

    /// <summary>Stokda yo'q yoki nofaol qator bormi — checkout'dan oldin ogohlantirish uchun.</summary>
    public bool HasUnavailableItems { get; init; }
}
