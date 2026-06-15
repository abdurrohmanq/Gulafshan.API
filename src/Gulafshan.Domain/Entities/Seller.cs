using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities;

public sealed class Seller : AuditableEntity
{
    private Seller() { }

    public Guid UserId { get; private set; }

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? MiddleName { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public Gender? Gender { get; private set; }
    public string? AvatarUrl { get; private set; }

    public string Phone { get; private set; } = string.Empty;
    public string? SecondaryPhone { get; private set; }
    public string? TelegramUsername { get; private set; }

    public string? PassportSeries { get; private set; }
    public string? PassportNumber { get; private set; }
    public string? Pinfl { get; private set; }

    public string? BankName { get; private set; }
    public string? BankCardNumber { get; private set; }
    public string? BankCardHolderName { get; private set; }

    public SellerStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }

    public Guid StoreId { get; private set; }
    public Store Store { get; private set; } = null!;

    public static Seller Create(
        Guid userId,
        string firstName,
        string lastName,
        string? middleName,
        string phone,
        Guid storeId)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            MiddleName = middleName,
            Phone = phone,
            StoreId = storeId,
            // Ariza adminga yuborildi — tasdiqlashni kutadi.
            Status = SellerStatus.Pending
        };

    /// <summary>Admin arizani tasdiqladi — sotuvchi savdo qila oladi.</summary>
    public void Approve()
    {
        Status = SellerStatus.Active;
        RejectionReason = null;
    }

    /// <summary>Admin arizani rad etdi (sababi bilan). Sotuvchi tuzatib qayta yuborishi mumkin.</summary>
    public void Reject(string reason)
    {
        Status = SellerStatus.Rejected;
        RejectionReason = reason;
    }

    public void Update(
        string firstName,
        string lastName,
        string? middleName,
        DateOnly? dateOfBirth,
        Gender? gender,
        string phone,
        string? secondaryPhone,
        string? telegramUsername,
        string? passportSeries,
        string? passportNumber,
        string? pinfl,
        string? bankName,
        string? bankCardNumber,
        string? bankCardHolderName)
    {
        FirstName = firstName;
        LastName = lastName;
        MiddleName = middleName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        Phone = phone;
        SecondaryPhone = secondaryPhone;
        TelegramUsername = telegramUsername;
        PassportSeries = passportSeries;
        PassportNumber = passportNumber;
        Pinfl = pinfl;
        BankName = bankName;
        BankCardNumber = bankCardNumber;
        BankCardHolderName = bankCardHolderName;
    }

    public void SetAvatarUrl(string avatarUrl) => AvatarUrl = avatarUrl;
}
