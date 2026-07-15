using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Persistence.Seeders;

/// <summary>
/// DEV-only bir martalik backfill: allaqachon seed qilingan kategoriyalarga soliq MXIK fiskal
/// ma'lumotini to'ldiradi (yangi ustunlar bo'sh qolganlarga). Faqat MxikCode == null bo'lganlarni
/// yangilaydi — shuning uchun bir marta ishlaydi va keyingi startuplarda o'tkazib yuboriladi.
/// Production'da CHAQIRILMAYDI: prod baza yangi seed bilan to'g'ri qiymatlarni oladi.
/// </summary>
internal sealed class CategoryFiscalBackfill(
    ApplicationDbContext db,
    ILogger<CategoryFiscalBackfill> logger)
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var categories = await db.Categories
            .Where(c => c.MxikCode == null)
            .ToListAsync(cancellationToken);

        if (categories.Count == 0)
        {
            logger.LogDebug("Fiskal backfill: to'ldirish shart emas (barcha kategoriyalarda MXIK bor)");
            return;
        }

        foreach (var category in categories)
        {
            var (mxikCode, packageCode, vatPercent) = CategoryFiscalData.Resolve(category.Name);
            category.SetFiscalInfo(mxikCode, packageCode, vatPercent);
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Fiskal backfill (dev): {Count} kategoriya MXIK bilan to'ldirildi", categories.Count);
    }
}
