namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Admin/SuperAdmin foydalanuvchi id'larini Identity xizmatidan oladi
/// (recipient sifatida notification yuborish uchun).
/// </summary>
public interface IAdminQueryService
{
    Task<IReadOnlyList<Guid>> GetAdminUserIdsAsync(CancellationToken ct = default);
}
