using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    // ═══════════════════════════════════════
    // 3. BUYURTMA ELEMENTI — OrderItem
    // ═══════════════════════════════════════

    public sealed class OrderItem : AuditableEntity
    {
        private OrderItem() { }

        public Guid OrderId { get; private set; }
        public Order Order { get; private set; } = null!;

        public Guid VariantId { get; private set; }
        public ProductVariant Variant { get; private set; } = null!;

        // Qaysi do'kondan (multi-seller)
        public Guid StoreId { get; private set; }
        public Store Store { get; private set; } = null!;

        // Snapshot — buyurtma vaqtidagi ma'lumot
        // Narx/nom o'zgarsa ham buyurtmadagi eski qiymat saqlanadi
        public string ProductName { get; private set; } = string.Empty;
        public string? VariantInfo { get; private set; }  // "14 sm, 6 oylik"
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        public decimal TotalPrice { get; private set; }

        // Har bir seller o'z itemini alohida boshqaradi
        public OrderItemStatus Status { get; private set; }
        public string? TrackingNumber { get; private set; }

        internal static OrderItem Create(
            Guid orderId, Guid variantId, Guid storeId,
            string productName, string? variantInfo,
            int quantity, decimal unitPrice)
        {
            return new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                VariantId = variantId,
                StoreId = storeId,
                ProductName = productName,
                VariantInfo = variantInfo,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalPrice = unitPrice * quantity,
                Status = OrderItemStatus.Pending
            };
        }

        // Seller tomondan boshqarish
        public void StartProcessing() => Status = OrderItemStatus.Processing;

        public void Ship(string trackingNumber)
        {
            TrackingNumber = trackingNumber;
            Status = OrderItemStatus.Shipped;
        }

        public void MarkDelivered() => Status = OrderItemStatus.Delivered;

        public void Cancel() => Status = OrderItemStatus.Cancelled;
    }
}
