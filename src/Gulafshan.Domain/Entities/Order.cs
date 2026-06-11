using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    /// <summary>
    /// Buyurtma (Order)
    /// </summary>
    public sealed class Order : AuditableEntity
    {
        private readonly List<OrderItem> _items = [];
        private Order() { }

        /// <summary>
        /// Seller tomonidan buyurtmaga berilgan noyob raqam.
        /// Masalan, "ORD-20240915-0001".
        /// </summary>
        public string OrderNumber { get; private set; } = string.Empty;

        /// <summary>
        /// Bu buyurtmani bergan mijozning identifikatori.
        /// </summary>
        public Guid CustomerId { get; private set; }
        public Customer Customer { get; private set; } = null!;

        /// <summary>
        /// Bu buyurtmaning yetkaziladigan manzilining identifikatori.
        /// </summary>
        public Guid ShippingAddressId { get; private set; }
        public Address ShippingAddress { get; private set; } = null!;

        /// <summary>
        /// Buyurtmadagi barcha mahsulotlarning narxlarining yig'indisi.
        /// </summary>
        public decimal Subtotal { get; private set; }

        /// <summary>
        /// Buyurtmaga qo'llanadigan chegirma miqdori. 
        /// Masalan, 10% chegirma bo'lsa, bu qiymat Subtotalning 10%iga teng bo'ladi.
        /// </summary>
        public decimal DiscountAmount { get; private set; }

        /// <summary>
        /// Buyurtmaning yetkazib berish uchun belgilangan to'lov miqdori.
        /// </summary>
        public decimal DeliveryFee { get; private set; }

        /// <summary>
        /// Buyurtmaning umumiy narxi.
        /// Bu Subtotaldan DiscountAmountni ayirib, 
        /// DeliveryFee qo'shgandan keyingi qiymat bo'ladi.
        /// </summary>
        public decimal Total { get; private set; }

        /// <summary>
        /// Buyurtmaning joriy holati.
        /// Masalan, Pending (kutilmoqda),
        /// Confirmed (tasdiqlangan), Shipped (yuborilgan), 
        /// Delivered (yetkazilgan), Cancelled (bekor qilingan) kabi qiymatlar bo'lishi mumkin.
        /// </summary>
        public OrderStatus Status { get; private set; }
        public PaymentStatus PaymentStatus { get; private set; }
        public string? PaymentMethod { get; private set; }

        // Izoh
        public string? CustomerNote { get; private set; }

        // Vaqt
        public DateTime PlacedAtUtc { get; private set; }
        public DateTime? CompletedAtUtc { get; private set; }
        public DateTime? CancelledAtUtc { get; private set; }

        // Navigatsiya
        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

        public static Order Create(
            Guid customerId,
            Guid shippingAddressId,
            string orderNumber,
            string? customerNote = null)
        {
            return new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                ShippingAddressId = shippingAddressId,
                OrderNumber = orderNumber,
                Status = OrderStatus.Pending,
                PaymentStatus = PaymentStatus.Pending,
                CustomerNote = customerNote,
                PlacedAtUtc = DateTime.UtcNow
            };
        }

        // Item qo'shish (savatdan)
        public OrderItem AddItem(
            Guid variantId, Guid storeId,
            string productName, string? variantInfo,
            int quantity, decimal unitPrice)
        {
            var item = OrderItem.Create(
                Id, variantId, storeId,
                productName, variantInfo,
                quantity, unitPrice);

            _items.Add(item);
            RecalculateSubtotal();
            return item;
        }

        // Narxlarni hisoblash
        private void RecalculateSubtotal()
        {
            Subtotal = _items.Sum(i => i.TotalPrice);
            Total = Subtotal - DiscountAmount + DeliveryFee;
        }

        public void SetDeliveryFee(decimal fee)
        {
            DeliveryFee = fee;
            Total = Subtotal - DiscountAmount + DeliveryFee;
        }

        // Status o'zgarishlari
        public void ConfirmPayment(string paymentMethod)
        {
            PaymentStatus = PaymentStatus.Paid;
            PaymentMethod = paymentMethod;
            Status = OrderStatus.Confirmed;
        }

        public void MarkCompleted()
        {
            Status = OrderStatus.Delivered;
            CompletedAtUtc = DateTime.UtcNow;
        }

        /// <summary>Faqat to'lov/jo'natishdan oldin bekor qilish mumkin.</summary>
        public bool CanBeCancelled => Status is OrderStatus.Pending or OrderStatus.Confirmed;

        public void Cancel()
        {
            Status = OrderStatus.Cancelled;
            CancelledAtUtc = DateTime.UtcNow;

            foreach (var item in _items)
                item.Cancel();
        }
    }
}
