namespace Gulafshan.Domain.Constants;

/// <summary>
/// Platforma biznes qoidalari. Hozircha const — kelajakda SuperAdmin uchun DB jadvaliga ko'chirilishi mumkin.
/// </summary>
public static class PlatformConstants
{
    /// <summary>Barcha mahsulotlar uchun yagona komissiya ulushi (10%).</summary>
    public const decimal DefaultCommissionRate = 0.10m;

    /// <summary>Yetkazilgandan keyin pul ushlab turiladigan kunlar (refund oynasi).</summary>
    public const int DefaultHoldPeriodDays = 3;

    // ─── Fiskalizatsiya defaultlari (soliq MXIK / Payme cheki) ───

    /// <summary>Default MXIK (IKPU) — "Бошқа турдаги гуллар ва уларнинг кўчатлари" (11 xonali kod + 6 nol).</summary>
    public const string DefaultMxikCode = "00602007041000000";

    /// <summary>Default MXIK'ning "дона" (шт) package kodi.</summary>
    public const string DefaultPackageCode = "1002354";

    /// <summary>QQS foizi — tirik o'simliklar uchun standart stavka (imtiyozsiz).</summary>
    public const decimal DefaultVatPercent = 12m;
}
