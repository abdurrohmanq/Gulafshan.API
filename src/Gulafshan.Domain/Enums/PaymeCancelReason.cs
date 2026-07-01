namespace Gulafshan.Domain.Enums;

/// <summary>Payme tranzaksiyasini bekor qilish sababi (Payme protokoli qiymatlari).</summary>
public enum PaymeCancelReason
{
    ReceiverNotFound = 1,
    ErrorOnProcessingCenter = 2,
    TransactionError = 3,
    TransactionTimeout = 4,
    Refund = 5,
    Exception = 10
}
