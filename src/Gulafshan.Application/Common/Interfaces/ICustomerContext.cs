namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Joriy foydalanuvchining Customer.Id'sini DB'dan (UserId → Customer) hal qiladi —
/// JWT claim'dan emas. Customer lazy yaratilgani uchun (faqat xarid harakatida) claim'da
/// bo'lmasligi mumkin; bu xizmat har doim joriy holatni qaytaradi. Per-request keshlanadi.
/// </summary>
public interface ICustomerContext
{
    /// <summary>Customer mavjud bo'lsa Id'sini, aks holda null qaytaradi.</summary>
    Task<Guid?> GetCustomerIdAsync(CancellationToken cancellationToken);
}
