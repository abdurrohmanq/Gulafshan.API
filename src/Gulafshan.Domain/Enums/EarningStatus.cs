namespace Gulafshan.Domain.Enums;

public enum EarningStatus
{
    Pending = 1,    // to'lov o'tdi, lekin item hali yetkazilmagan
    Held = 2,       // yetkazildi, hold davri (refund mumkin)
    Available = 3,  // hold tugadi, payout ga tayyor (refund oynasi yopiq)
    PaidOut = 4,    // sellerga to'langan
    Reversed = 5    // refund qilingan
}
