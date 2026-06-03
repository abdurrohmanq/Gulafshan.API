namespace Gulafshan.Domain.Enums
{
    public enum SellerStatus
    {
        Draft = 0,      // endigina yaratildi, ma'lumotlar to'ldirilmoqda
        Pending = 1,    // ariza yuborildi, admin ko'rib chiqmoqda
        Active = 2,     // tasdiqlangan, savdo qila oladi
        Rejected = 3,   // rad etilgan (sababi: RejectionReason)
        Suspended = 4   // to'xtatilgan (qoidabuzarlik uchun)
    }
}
