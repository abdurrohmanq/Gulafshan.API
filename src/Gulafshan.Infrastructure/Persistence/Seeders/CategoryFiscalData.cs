using Gulafshan.Domain.Constants;

namespace Gulafshan.Infrastructure.Persistence.Seeders;

/// <summary>
/// Kategoriya nomi (Uz) → soliq MXIK fiskal ma'lumot. Seeder va dev backfill uchun umumiy manba.
/// Faqat tasnif.soliq.uz ro'yxatiga aniq mos tushgan o'simliklar; qolganlari default MXIK oladi.
/// MXIK saqlanadigan qiymat = 11 xonali subpozitsiya kodi + "000000". Manba: tasnif.soliq.uz cls-api.
/// </summary>
internal static class CategoryFiscalData
{
    private const string MxikZeroSuffix = "000000";

    private static readonly Dictionary<string, (string SubCode, string PackageCode)> ByName = new()
    {
        ["Orkideya"] = ("00602007015", "1000998"),
        ["Anturium"] = ("00602007031", "1001030"),
        ["Fialka"] = ("00602007035", "1001038"),
        ["Begoniya"] = ("00602007037", "1001042"),
        ["Kalanxoe"] = ("00602007006", "1000978"),
        ["Difenbaxiya"] = ("00602007030", "1001028"),
        ["Aglaonema"] = ("00602007032", "1001032"),
        ["Drasena"] = ("00602007004", "1000972"),
        ["Sansevieriya"] = ("00602007012", "1000992"),
        ["Stsindapsus"] = ("00602007014", "1000996"),
        ["Zamiokulkas"] = ("00602007028", "1001024"),
        ["Gortenziya"] = ("00602007025", "1001018"),
        ["Flox"] = ("00602007029", "1001026"),
        ["Astra"] = ("00602007038", "1001044"),
        ["Georgin"] = ("00602007040", "1002352"),
        ["Atirgul"] = ("00602007019", "1001006"),
    };

    /// <summary>Nomi bo'yicha (MxikCode 17-xonali, PackageCode, VatPercent); mos kelmasa default MXIK.</summary>
    public static (string MxikCode, string PackageCode, decimal VatPercent) Resolve(string uzName)
        => ByName.TryGetValue(uzName, out var fiscal)
            ? (fiscal.SubCode + MxikZeroSuffix, fiscal.PackageCode, PlatformConstants.DefaultVatPercent)
            : (PlatformConstants.DefaultMxikCode, PlatformConstants.DefaultPackageCode, PlatformConstants.DefaultVatPercent);
}
