namespace Gulafshan.Core.Constants;

/// <summary>
/// Qo'llab-quvvatlanadigan til kodlari va Accept-Language sarlavhasini normallashtirish.
/// Localizable entitylar (GetLocalizedName) shu kodlardan foydalanadi.
/// </summary>
public static class AppLanguages
{
    public const string Uzbek = "uz";
    public const string Russian = "ru";
    public const string English = "en";
    public const string Karakalpak = "ka";

    public const string Default = Uzbek;

    private static readonly string[] Supported = [Uzbek, Russian, English, Karakalpak];

    /// <summary>
    /// "ru-RU,ru;q=0.9" yoki "uz" kabi qiymatdan birinchi qo'llab-quvvatlanadigan
    /// til kodini ajratadi. Topilmasa — Default (uz).
    /// </summary>
    public static string Normalize(string? acceptLanguage)
    {
        if (string.IsNullOrWhiteSpace(acceptLanguage))
            return Default;

        var primary = acceptLanguage.Split(',')[0].Split('-')[0].Split(';')[0].Trim().ToLowerInvariant();
        return Supported.Contains(primary) ? primary : Default;
    }
}
