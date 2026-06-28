using System.Net.Http.Json;
using Gulafshan.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Notifications;

/// <summary>
/// Admin id'larini Identity xizmatidan oladi (`GET /api/v1/users/admin-ids`) va qisqa muddat
/// keshlaydi — har bir ariza uchun xizmatlararo HTTP chaqiruvi takrorlanmaydi (kechikishni kamaytiradi).
/// Identity ishlamasa — bo'sh ro'yxat qaytaradi (notification yaratish biznes oqimni buzmasligi kerak).
/// </summary>
internal sealed class AdminQueryService(
    HttpClient http,
    IMemoryCache cache,
    ILogger<AdminQueryService> logger) : IAdminQueryService
{
    private const string CacheKey = "notifications.admin-user-ids";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(2);

    public async Task<IReadOnlyList<Guid>> GetAdminUserIdsAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(CacheKey, out IReadOnlyList<Guid>? cached) && cached is not null)
            return cached;

        try
        {
            IReadOnlyList<Guid> ids = await http.GetFromJsonAsync<List<Guid>>("/api/v1/users/admin-ids", ct) ?? [];
            cache.Set(CacheKey, ids, CacheTtl);
            return ids;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Identity'dan admin id'larini olishda xato");
            return [];
        }
    }
}
