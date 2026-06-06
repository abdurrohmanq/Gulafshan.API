namespace Gulafshan.Domain.Entities
{
    // 1. SAVAT — CartItem

    public sealed class CartItem
    {
        public Guid CustomerId { get; private set; }
        public Customer Customer { get; set; }
        public Guid ProductVariantId { get; private set; }
        public ProductVariant ProductVariant { get; private set; } = null!;
        public int Quantity { get; private set; }
        public DateTime AddedAtUtc { get; private set; }

        private CartItem() { }

        public static CartItem Create(Guid customerId, Guid variantId, int quantity)
        {
            return new CartItem
            {
                CustomerId = customerId,
                ProductVariantId = variantId,
                Quantity = quantity,
                AddedAtUtc = DateTime.UtcNow
            };
        }

        public void UpdateQuantity(int quantity) => Quantity = quantity;
        public void IncrementQuantity(int amount = 1) => Quantity += amount;
    }
}
