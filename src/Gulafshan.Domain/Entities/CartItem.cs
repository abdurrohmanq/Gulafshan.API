namespace Gulafshan.Domain.Entities
{
    /// <summary>
    /// SAVAT — CartItem. Customer'ga emas, User'ga (UserId) bog'langan: login qilgan
    /// har qanday foydalanuvchi (hali Customer bo'lmasa ham) savatga ega bo'la oladi.
    /// Mehmon (login qilmagan) savati esa client-side (localStorage) — serverda saqlanmaydi.
    /// </summary>
    public sealed class CartItem
    {
        public Guid UserId { get; private set; }
        public Guid ProductVariantId { get; private set; }
        public ProductVariant ProductVariant { get; private set; } = null!;
        public int Quantity { get; private set; }
        public DateTime AddedAtUtc { get; private set; }

        private CartItem() { }

        public static CartItem Create(Guid userId, Guid variantId, int quantity)
        {
            return new CartItem
            {
                UserId = userId,
                ProductVariantId = variantId,
                Quantity = quantity,
                AddedAtUtc = DateTime.UtcNow
            };
        }

        public void UpdateQuantity(int quantity) => Quantity = quantity;
        public void IncrementQuantity(int amount = 1) => Quantity += amount;
    }
}
