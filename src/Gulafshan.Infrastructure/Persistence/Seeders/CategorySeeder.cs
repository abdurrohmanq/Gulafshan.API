using Gulafshan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gulafshan.Infrastructure.Persistence.Seeders;

/// <summary>
/// Production kategoriya daraxti (uz | ru | en). Idempotent — kategoriya bo'lsa o'tkazib yuboradi.
/// O'simlik shoxlari (Xonaki, Bog') requiresCareGuide=true (bolalarga meros).
/// </summary>
internal sealed class CategorySeeder(ApplicationDbContext db, ILogger<CategorySeeder> logger)
{
    private sealed record Node(string Uz, string Ru, string En, Node[]? Children = null);

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Categories.AnyAsync(cancellationToken))
        {
            logger.LogDebug("Kategoriyalar allaqachon mavjud — seed o'tkazib yuborildi");
            return;
        }

        var order = 1;
        foreach (var root in Roots)
        {
            var requiresCareGuide = root.En is "Indoor Plants" or "Outdoor & Garden";
            AddNode(root, parentId: null, requiresCareGuide, order++);
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Kategoriya daraxti seed qilindi");
    }

    private void AddNode(Node node, Guid? parentId, bool requiresCareGuide, int sortOrder)
    {
        var category = Category.Create(
            node.Uz, node.Ru, node.En, nameKa: null,
            Slugify(node.En), description: null, parentId, sortOrder, requiresCareGuide);

        // Soliq MXIK fiskal ma'lumotlari: nomi tasnif ro'yxatiga tushsa — o'z kodi, aks holda default.
        var (mxikCode, packageCode, vatPercent) = CategoryFiscalData.Resolve(node.Uz);
        category.SetFiscalInfo(mxikCode, packageCode, vatPercent);

        db.Categories.Add(category);

        if (node.Children is null) return;

        var childOrder = 1;
        foreach (var child in node.Children)
            AddNode(child, category.Id, requiresCareGuide, childOrder++);
    }

    /// <summary>Inglizcha nomdan unikal slug: kichik harf, alfanumerik bo'lmaganlar tire.</summary>
    private static string Slugify(string en)
    {
        var chars = en.ToLowerInvariant().Replace("'", "")
            .Select(c => char.IsLetterOrDigit(c) ? c : '-');
        var slug = new string(chars.ToArray());
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }

    private static readonly Node[] Roots =
    [
        new("Xonaki o'simliklar", "Комнатные растения", "Indoor Plants",
        [
            new("Guldor o'simliklar", "Декоративноцветущие", "Flowering Plants",
            [
                new("Orkideya", "Орхидея", "Orchid"),
                new("Anturium", "Антуриум", "Anthurium"),
                new("Spatifillum", "Спатифиллум", "Peace Lily"),
                new("Fialka", "Фиалка", "African Violet"),
                new("Begoniya", "Бегония", "Begonia"),
                new("Geran", "Герань", "Geranium"),
                new("Gibiskus", "Гибискус", "Hibiscus"),
                new("Klivia", "Кливия", "Clivia"),
                new("Siklamen", "Цикламен", "Cyclamen"),
                new("Azaleya", "Азалия", "Azalea"),
                new("Kalla", "Калла", "Calla Lily"),
                new("Buganviliya", "Бугенвиллия", "Bougainvillea"),
                new("Kalanxoe", "Каланхоэ", "Kalanchoe"),
            ]),
            new("Bargli dekorativ o'simliklar", "Декоративнолиственные", "Foliage Plants",
            [
                new("Monstera", "Монстера", "Monstera"),
                new("Filodendron", "Филодендрон", "Philodendron"),
                new("Fikus", "Фикус", "Ficus"),
                new("Difenbaxiya", "Диффенбахия", "Dieffenbachia"),
                new("Kalateya", "Калатея", "Calathea"),
                new("Maranta", "Маранта", "Prayer Plant"),
                new("Alokaziya", "Алоказия", "Alocasia"),
                new("Aglaonema", "Аглаонема", "Aglaonema"),
                new("Drasena", "Драцена", "Dracaena"),
                new("Sansevieriya", "Сансевиерия", "Snake Plant"),
                new("Zamiokulkas", "Замиокулькас", "ZZ Plant"),
                new("Kroton", "Кротон", "Croton"),
                new("Xlorofitum", "Хлорофитум", "Spider Plant"),
                new("Kaladium", "Каладиум", "Caladium"),
                new("Aralia", "Аралия", "Aralia"),
                new("Kolokaziya", "Колоказия", "Colocasia"),
            ]),
            new("Sukkulentlar", "Суккуленты", "Succulents",
            [
                new("Echeveriya", "Эхеверия", "Echeveria"),
                new("Aloe", "Алоэ", "Aloe"),
                new("Xavortiya", "Хавортия", "Haworthia"),
                new("Krassula", "Толстянка", "Jade Plant"),
                new("Sedum", "Седум", "Stonecrop"),
                new("Litops", "Литопс", "Living Stone"),
                new("Agava", "Агава", "Agave"),
                new("Gasteriya", "Гастерия", "Gasteria"),
            ]),
            new("Kaktuslar", "Кактусы", "Cacti",
            [
                new("Mammillyariya", "Маммиллярия", "Mammillaria"),
                new("Exinopsis", "Эхинопсис", "Echinopsis"),
                new("Opunsiya", "Опунция", "Prickly Pear"),
                new("Gimnokalitsium", "Гимнокалициум", "Gymnocalycium"),
                new("Rojdestvo kaktusi", "Шлюмбергера", "Christmas Cactus"),
                new("Sereus", "Цереус", "Cereus"),
            ]),
            new("Palmalar", "Пальмы", "Palms",
            [
                new("Areka palma", "Арека", "Areca Palm"),
                new("Kentiya", "Кентия", "Kentia Palm"),
                new("Xamedoreya", "Хамедорея", "Parlor Palm"),
                new("Yukka", "Юкка", "Yucca"),
                new("Xamerops", "Хамеропс", "Fan Palm"),
            ]),
            new("Lianalar va osma o'simliklar", "Лианы и ампельные", "Climbing & Trailing",
            [
                new("Potos", "Эпипремнум", "Pothos"),
                new("Singonium", "Сингониум", "Arrowhead"),
                new("Stsindapsus", "Сциндапсус", "Satin Pothos"),
                new("Xoyya", "Хойя", "Wax Plant"),
                new("Sissus", "Циссус", "Grape Ivy"),
                new("Plektrantus", "Плектрантус", "Swedish Ivy"),
                new("Tradeskansiya", "Традесканция", "Spiderwort"),
            ]),
            new("Paporotniklar", "Папоротники", "Ferns",
            [
                new("Nefrolepis", "Нефролепис", "Boston Fern"),
                new("Asplenium", "Асплениум", "Bird's Nest Fern"),
                new("Adiantum", "Адиантум", "Maidenhair Fern"),
                new("Platiserium", "Платицериум", "Staghorn Fern"),
            ]),
            new("Bromeliyalar", "Бромелиевые", "Bromeliads",
            [
                new("Exmeya", "Эхмея", "Aechmea"),
                new("Vrieziya", "Вриезия", "Vriesea"),
                new("Tillandsiya", "Тилландсия", "Tillandsia"),
                new("Guzmaniya", "Гузмания", "Guzmania"),
            ]),
        ]),
        new("Bog' va tashqi o'simliklar", "Садовые и уличные растения", "Outdoor & Garden",
        [
            new("Dekorativ ignabargli daraxtlar", "Хвойные декоративные", "Coniferous Trees",
            [
                new("Tuya", "Туя", "Thuja"),
                new("Archa", "Можжевельник", "Juniper"),
                new("Yel", "Ель", "Spruce"),
                new("Qarag'ay", "Сосна", "Pine"),
                new("Kiparis", "Кипарис", "Cypress"),
            ]),
            new("Dekorativ bargli daraxtlar", "Лиственные декоративные", "Ornamental Trees",
            [
                new("Klyon", "Клён", "Maple"),
                new("Bonsai", "Бонсай", "Bonsai"),
                new("Katalpa", "Катальпа", "Catalpa"),
                new("Iva", "Ива", "Willow"),
                new("Topiariy", "Топиарий", "Topiary"),
            ]),
            new("Mevali daraxt va ko'chatlar", "Плодовые деревья и саженцы", "Fruit Trees & Saplings",
            [
                new("Limon", "Лимон", "Lemon"),
                new("Mandarin", "Мандарин", "Mandarin"),
                new("Apelsin", "Апельсин", "Orange"),
                new("Anor", "Гранат", "Pomegranate"),
                new("Anjir", "Инжир", "Fig"),
                new("Xurmo", "Хурма", "Persimmon"),
                new("Olma", "Яблоня", "Apple"),
                new("Uzum", "Виноград", "Grape"),
                new("Nok", "Груша", "Pear"),
                new("O'rik", "Абрикос", "Apricot"),
            ]),
            new("Dekorativ butalar", "Декоративные кустарники", "Ornamental Shrubs",
            [
                new("Gortenziya", "Гортензия", "Hydrangea"),
                new("Spireya", "Спирея", "Spirea"),
                new("Buksus", "Самшит", "Boxwood"),
                new("Jasmin", "Жасмин", "Jasmine"),
                new("Siren", "Сирень", "Lilac"),
                new("Barbaris", "Барбарис", "Barberry"),
                new("Forziya", "Форзиция", "Forsythia"),
            ]),
            new("Bog' gullari", "Садовые цветы", "Garden Flowers",
            [
                new("Atirgul", "Роза", "Rose"),
                new("Pion", "Пион", "Peony"),
                new("Lola", "Тюльпан", "Tulip"),
                new("Nargis", "Нарцисс", "Daffodil"),
                new("Xrizantema", "Хризантема", "Chrysanthemum"),
                new("Lavanda", "Лаванда", "Lavender"),
                new("Petuniya", "Петуния", "Petunia"),
                new("Gladiolus", "Гладиолус", "Gladiolus"),
                new("Georgin", "Георгина", "Dahlia"),
                new("Liliya", "Лилия", "Lily"),
                new("Flox", "Флокс", "Phlox"),
                new("Astra", "Астра", "Aster"),
            ]),
        ]),
        new("Urug' va ekish materiali", "Семена и посадочный материал", "Seeds & Planting Material",
        [
            new("Gul urug'lari", "Семена цветов", "Flower Seeds"),
            new("Sabzavot urug'lari", "Семена овощей", "Vegetable Seeds"),
            new("Ko'k-zira urug'lari", "Семена зелени и пряностей", "Herb Seeds"),
            new("Ko'chatlar", "Рассада", "Seedlings"),
            new("Piyozbosh va tuganaklar", "Луковицы и клубни", "Bulbs & Tubers"),
        ]),
        new("Tuvak va idishlar", "Горшки и кашпо", "Pots & Planters",
        [
            new("Keramik tuvaklar", "Керамические горшки", "Ceramic Pots"),
            new("Plastik tuvaklar", "Пластиковые горшки", "Plastic Pots"),
            new("Osma kashpolar", "Подвесные кашпо", "Hanging Planters"),
            new("Avtosug'orish tuvaklar", "Горшки с автополивом", "Self-watering Pots"),
            new("Pol kashpolari", "Напольные кашпо", "Floor Planters"),
            new("Tagliklar va podstavkalar", "Поддоны и подставки", "Saucers & Stands"),
        ]),
        new("Tuproq va substratlar", "Грунт и субстраты", "Soil & Substrates",
        [
            new("Universal tuproq", "Универсальный грунт", "Universal Soil Mix"),
            new("Orkideya substrati", "Субстрат для орхидей", "Orchid Bark Mix"),
            new("Sukkulent va kaktus tuprog'i", "Грунт для суккулентов и кактусов", "Cactus & Succulent Mix"),
            new("Kokos substrati", "Кокосовый субстрат", "Coco Coir"),
            new("Perlit va vermikulit", "Перлит и вермикулит", "Perlite & Vermiculite"),
            new("Drenaj", "Дренаж", "Drainage"),
        ]),
        new("O'g'itlar va himoya", "Удобрения и защита", "Fertilizers & Care",
        [
            new("Universal o'g'itlar", "Универсальные удобрения", "Universal Fertilizers"),
            new("Guldor o'simliklar uchun", "Для цветущих растений", "For Flowering Plants"),
            new("Bargli o'simliklar uchun", "Для лиственных растений", "For Foliage Plants"),
            new("Orkideya uchun", "Для орхидей", "For Orchids"),
            new("Zararkunandalarga qarshi", "Средства от вредителей", "Pest Control"),
            new("Kasalliklarga qarshi", "Средства от болезней", "Disease Control"),
            new("O'sish stimulyatorlari", "Стимуляторы роста", "Growth Stimulants"),
        ]),
        new("Asbob va aksessuarlar", "Инструменты и аксессуары", "Tools & Accessories",
        [
            new("Bog' asboblari", "Садовые инструменты", "Garden Tools"),
            new("Sug'orish idishlari", "Лейки", "Watering Cans"),
            new("Purkagichlar", "Опрыскиватели", "Sprayers"),
            new("Qo'lqop va fartuk", "Перчатки и фартуки", "Gloves & Aprons"),
            new("O'simlik tayanchlari", "Опоры для растений", "Plant Supports"),
            new("Fitolampalar", "Фитолампы", "Grow Lights"),
            new("Namlik o'lchagichlar", "Измерители влажности", "Moisture Meters"),
            new("Dekorativ aksessuarlar", "Декоративные аксессуары", "Decorative Accessories"),
        ]),
    ];
}
