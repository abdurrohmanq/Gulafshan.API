namespace Gulafshan.Domain.Enums
{
    public enum OrderItemStatus
    {
        Pending = 1,       // seller hali ko'rmagan
        Processing = 2,    // seller tayyorlamoqda
        Shipped = 3,       // jo'natildi
        Delivered = 4,     // yetkazildi
        Cancelled = 5      // bekor qilindi
    }
}
