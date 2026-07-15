namespace Gulafshan.Domain.Entities;

/// <summary>
/// Sevimlilar (wishlist) — foydalanuvchi (UserId) bilan bog'langan, Customer bilan emas.
/// Sabab: Customer faqat birinchi buyurtmadan oldin yaratiladi, wishlist esa undan oldin ham kerak.
/// </summary>
public sealed class Wishlist
{
    public Guid UserId { get; private set; }
    public Guid ProductId { get; private set; }
    public DateTime AddedAtUtc { get; private set; }

    public Product Product { get; private set; } = null!;

    private Wishlist() { }

    public static Wishlist Create(Guid userId, Guid productId)
        => new()
        {
            UserId = userId,
            ProductId = productId,
            AddedAtUtc = DateTime.UtcNow
        };
}
