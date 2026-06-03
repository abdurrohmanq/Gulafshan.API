using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities
{
    public class Seller : AuditableEntity
    {
        // ─── Identity bog'lanish ───
        public Guid UserId { get; private set; }

        // ─── Shaxsiy ma'lumotlar ───
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string? MiddleName { get; private set; }
        public DateOnly? DateOfBirth { get; private set; }
        public Gender? Gender { get; private set; }
        public string? AvatarUrl { get; private set; }

        // ─── Aloqa ───
        public string Phone { get; private set; } = string.Empty;
        public string? SecondaryPhone { get; private set; }
        public string? TelegramUsername { get; private set; }

        // ─── Hujjatlar (verifikatsiya uchun) ───
        public string? PassportSeries { get; private set; }
        public string? PassportNumber { get; private set; }
        public string? Pinfl { get; private set; }

        // ─── To'lov ma'lumotlari ───
        public string? BankName { get; private set; }
        public string? BankCardNumber { get; private set; }
        public string? BankCardHolderName { get; private set; }

        // ─── Status ───
        public SellerStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }
        public Guid StoreId { get; set; }
        public Store Store { get; set; } = null!;
    }
}
