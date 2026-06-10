namespace Gulafshan.Application.Common.Constants;

public static class ValidationPatterns
{
    /// <summary>
    /// URL uchun qulay slug: kichik lotin harflar va raqamlar, defis bilan ajratilgan.
    /// Masalan: "monstera-deliciosa", "plants".
    /// </summary>
    public const string Slug = @"^[a-z0-9]+(?:-[a-z0-9]+)*$";

    /// <summary>
    /// O'zbekiston telefon raqami: +998XXXXXXXXX.
    /// </summary>
    public const string UzbekPhone = @"^\+998\d{9}$";
}
