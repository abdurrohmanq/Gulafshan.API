namespace Gulafshan.Domain.Entities.Commons
{
    /// <summary>
    /// Localizable entitylar uchun joriy tilga mos nomni olish. Til kodi (uz/ru/en/ka)
    /// bo'yicha tanlaydi; tanlangan til bo'sh bo'lsa — asosiy (Name, o'zbekcha) ga qaytadi.
    /// </summary>
    public static class LocalizableEntityExtensions
    {
        public static string GetLocalizedName(this ILocalizableEntity entity, string? language)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var localized = NormalizeLanguage(language) switch
            {
                "ru" => entity.NameRu,
                "en" => entity.NameEn,
                "ka" => entity.NameKa,
                _ => entity.Name,
            };

            return string.IsNullOrWhiteSpace(localized) ? entity.Name : localized;
        }

        private static string NormalizeLanguage(string? language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return "uz";

            // "ru-RU", "en-US" kabi qiymatlardan faqat til kodini olamiz.
            return language.Trim().ToLowerInvariant()[..Math.Min(2, language.Trim().Length)];
        }
    }
}
