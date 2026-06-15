using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Persistence.Seeders;

/// <summary>
/// Production atributlari. Atributlar eng umumiy kategoriyaga biriktiriladi —
/// meros (CategoryAttributeResolver) ularni barcha avlod kategoriyalarga uzatadi.
/// Masalan "indoor-plants" atributlari Orkideya, Monstera va h.k. ga ko'rinadi.
/// Idempotent — bitta atribut bo'lsa ham o'tkazib yuboradi.
/// </summary>
internal sealed class CategoryAttributeSeeder(ApplicationDbContext db, ILogger<CategoryAttributeSeeder> logger)
{
    private sealed record Attr(
        string Name,
        string Slug,
        AttributeType Type,
        string[]? Options = null,
        string? Unit = null,
        bool IsRequired = false,
        bool IsFilterable = true);

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.CategoryAttributes.AnyAsync(cancellationToken))
        {
            logger.LogDebug("Kategoriya atributlari allaqachon mavjud — seed o'tkazib yuborildi");
            return;
        }

        var categoryIdBySlug = await db.Categories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Slug, c => c.Id, cancellationToken);

        var added = 0;
        foreach (var (categorySlug, attributes) in AttributesByCategory)
        {
            if (!categoryIdBySlug.TryGetValue(categorySlug, out var categoryId))
            {
                logger.LogWarning("Atribut seed: '{Slug}' kategoriya topilmadi — o'tkazib yuborildi", categorySlug);
                continue;
            }

            var sortOrder = 10;
            foreach (var a in attributes)
            {
                db.CategoryAttributes.Add(CategoryAttribute.Create(
                    categoryId, a.Name, a.Slug, a.Type,
                    a.Options?.ToList() ?? [],
                    a.Unit, sortOrder, a.IsRequired, a.IsFilterable));
                sortOrder += 10;
                added++;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Kategoriya atributlari seed qilindi: {Count}", added);
    }

    // Eng umumiy kategoriyaga biriktiramiz; meros pastga uzatadi.
    private static readonly IReadOnlyDictionary<string, Attr[]> AttributesByCategory = new Dictionary<string, Attr[]>
    {
        // ===== Xonaki o'simliklar (barcha xonaki o'simliklarga meros) =====
        ["indoor-plants"] =
        [
            new("Balandlik", "balandlik", AttributeType.Number, Unit: "sm"),
            new("Tuvak diametri", "tuvak-diametri", AttributeType.Number, Unit: "sm"),
            new("Yorug'lik talabi", "yoruglik", AttributeType.Select,
                ["To'g'ridan-to'g'ri quyosh", "Yorqin tarqoq yorug'lik", "Yarim soya", "Soya"]),
            new("Sug'orish", "sugorish", AttributeType.Select,
                ["Kam (haftada 1 marta)", "O'rtacha (haftada 2 marta)", "Tez-tez (deyarli har kuni)"]),
            new("Parvarish darajasi", "parvarish-darajasi", AttributeType.Select,
                ["Oson", "O'rtacha", "Murakkab"]),
            new("Havoni tozalaydi", "havoni-tozalaydi", AttributeType.Boolean),
            new("Uy hayvonlariga xavfsiz", "hayvonlarga-xavfsiz", AttributeType.Boolean),
        ],

        // ===== Guldor o'simliklar (Orkideya, Anturium, ...) =====
        ["flowering-plants"] =
        [
            new("Gul rangi", "gul-rangi", AttributeType.Select,
                ["Oq", "Pushti", "Qizil", "Sariq", "To'q sariq", "Binafsha", "Ko'k", "Aralash"],
                IsRequired: true),
            new("Gullash davri", "gullash-davri", AttributeType.Select,
                ["Bahor", "Yoz", "Kuz", "Qish", "Yil bo'yi"]),
            new("Xushbo'y hidi bor", "xushboy", AttributeType.Boolean),
        ],

        // ===== Bargli dekorativ o'simliklar (Monstera, Fikus, ...) =====
        ["foliage-plants"] =
        [
            new("Barg rangi", "barg-rangi", AttributeType.Select,
                ["Yashil", "To'q yashil", "Ola-bula (variegata)", "Qizg'ish", "Kumushrang"]),
            new("Barg shakli", "barg-shakli", AttributeType.Select,
                ["Yirik bargli", "Mayda bargli", "O'yilgan (perforatsiyali)", "Uzun/lansetsimon"]),
        ],

        // ===== Bog' va tashqi o'simliklar (barcha tashqi o'simliklarga meros) =====
        ["outdoor-garden"] =
        [
            new("Balandlik", "balandlik", AttributeType.Number, Unit: "sm"),
            new("Quyosh talabi", "quyosh", AttributeType.Select,
                ["To'liq quyosh", "Yarim soya", "Soya"]),
            new("Sovuqqa chidamli", "sovuqqa-chidamli", AttributeType.Boolean),
            new("Sug'orish", "sugorish", AttributeType.Select,
                ["Kam", "O'rtacha", "Ko'p"]),
        ],

        // ===== Bog' gullari (Atirgul, Lola, ...) =====
        ["garden-flowers"] =
        [
            new("Gul rangi", "gul-rangi", AttributeType.Select,
                ["Oq", "Pushti", "Qizil", "Sariq", "To'q sariq", "Binafsha", "Ko'k", "Aralash"],
                IsRequired: true),
            new("Gullash davri", "gullash-davri", AttributeType.Select,
                ["Bahor", "Yoz", "Kuz"]),
            new("Hayot davri", "hayot-davri", AttributeType.Select,
                ["Bir yillik", "Ikki yillik", "Ko'p yillik"]),
        ],

        // ===== Mevali daraxt va ko'chatlar =====
        ["fruit-trees-saplings"] =
        [
            new("Hosilga kirish yoshi", "hosil-yoshi", AttributeType.Number, Unit: "yil"),
            new("Yetishtirish joyi", "yetishtirish-joyi", AttributeType.Select,
                ["Ochiq yer", "Tuvak/konteyner", "Issiqxona"]),
            new("O'z-o'zini changlatadi", "oz-changlatadi", AttributeType.Boolean),
        ],

        // ===== Dekorativ ignabargli daraxtlar =====
        ["coniferous-trees"] =
        [
            new("Doim yashil", "doim-yashil", AttributeType.Boolean),
        ],

        // ===== Urug' va ekish materiali (barcha urug'larga meros) =====
        ["seeds-planting-material"] =
        [
            new("Ekish davri", "ekish-davri", AttributeType.Select,
                ["Bahor", "Yoz", "Kuz", "Qish", "Yil bo'yi"]),
            new("Unib chiqish muddati", "unib-chiqish", AttributeType.Number, Unit: "kun"),
            new("Paketdagi soni", "paket-soni", AttributeType.Number, Unit: "dona"),
            new("Navi", "navi", AttributeType.Text, IsFilterable: false),
        ],

        // ===== Tuvak va idishlar (barcha tuvaklarga meros) =====
        ["pots-planters"] =
        [
            new("Material", "material", AttributeType.Select,
                ["Keramika", "Plastik", "Sopol (terakota)", "Beton", "Metall", "Yog'och", "Tola (fiberglass)"],
                IsRequired: true),
            new("Diametr", "diametr", AttributeType.Number, Unit: "sm", IsRequired: true),
            new("Balandlik", "balandlik", AttributeType.Number, Unit: "sm"),
            new("Rang", "rang", AttributeType.Select,
                ["Oq", "Qora", "Kulrang", "Jigarrang", "Terakota", "Yashil", "Ko'k", "Bejeviy"]),
            new("Drenaj teshigi bor", "drenaj-teshigi", AttributeType.Boolean),
            new("Taglik bilan", "taglik-bilan", AttributeType.Boolean, IsFilterable: false),
        ],

        // ===== Tuproq va substratlar =====
        ["soil-substrates"] =
        [
            new("Hajmi", "hajmi", AttributeType.Number, Unit: "litr"),
            new("Kislotalik (pH)", "ph", AttributeType.Select,
                ["Kislotali", "Neytral", "Ishqoriy"]),
            new("Organik", "organik", AttributeType.Boolean),
            new("Tarkibi", "tarkibi", AttributeType.Text, IsFilterable: false),
        ],

        // ===== O'g'itlar va himoya =====
        ["fertilizers-care"] =
        [
            new("Shakli", "shakli", AttributeType.Select,
                ["Suyuq", "Granula", "Kukun", "Tayoqcha (palochka)"], IsRequired: true),
            new("Hajmi / Og'irligi", "hajmi-ogirligi", AttributeType.Number, Unit: "ml/g"),
            new("Organik", "organik", AttributeType.Boolean),
            new("Tarkibi (NPK)", "npk", AttributeType.Text, IsFilterable: false),
        ],

        // ===== Asbob va aksessuarlar =====
        ["tools-accessories"] =
        [
            new("Material", "material", AttributeType.Select,
                ["Metall", "Plastik", "Yog'och", "Rezina", "Aralash"]),
            new("Brend", "brend", AttributeType.Text, IsFilterable: false),
            new("Kafolat muddati", "kafolat", AttributeType.Number, Unit: "oy", IsFilterable: false),
        ],
    };
}
