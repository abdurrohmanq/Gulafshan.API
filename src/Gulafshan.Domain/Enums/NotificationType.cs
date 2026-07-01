namespace Gulafshan.Domain.Enums;

public enum NotificationType
{
    // Admin uchun (1-9)
    SellerApplicationSubmitted = 1,
    ComplaintReceived = 2,
    PayoutRequested = 3,

    // Seller uchun (10-19)
    NewOrder = 10,
    NewInquiry = 11,
    ApplicationApproved = 12,
    ApplicationRejected = 13,
    NewReview = 14,
    RefundRequested = 15,
    PayoutCompleted = 16,

    // Customer uchun (20-29)
    OrderConfirmed = 20,
    OrderShipped = 21,
    OrderDelivered = 22,
    OrderCancelled = 23,
    InquiryAnswered = 24,
    RefundApproved = 25,
    RefundRejected = 26
}
