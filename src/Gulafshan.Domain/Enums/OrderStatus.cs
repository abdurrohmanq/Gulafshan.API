namespace Gulafshan.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 1,       // yaratildi, to'lov kutilmoqda
        Confirmed = 2,     // to'lov qilindi
        Shipped = 3,       // barcha itemlar jo'natildi
        Delivered = 4,     // yetkazildi
        Cancelled = 5      // bekor qilindi
    }
}
