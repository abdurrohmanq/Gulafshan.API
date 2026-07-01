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
}
