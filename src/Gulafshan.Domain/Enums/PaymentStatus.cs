namespace Gulafshan.Domain.Enums
{
    public enum PaymentStatus
    {
        Pending = 1,       // to'lov kutmoqda
        Paid = 2,     // to'lov amalga oshirildi
        Failed = 3,        // to'lov xato bo'ldi
        Refunded = 4       // to'lov qaytarildi
    }
}
