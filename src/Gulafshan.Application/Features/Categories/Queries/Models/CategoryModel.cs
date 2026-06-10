namespace Gulafshan.Application.Features.Categories.Queries.Models;

public sealed record CategoryModel
{
    public Guid Id { get; init; }
    public Guid? ParentId { get; init; }

    /// <summary>
    /// Uzbekcha nomi
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Ruscha nomi
    /// </summary>
    public string NameRu { get; init; } = string.Empty;

    /// <summary>
    /// Inglizcha nomi
    /// </summary>
    public string? NameEn { get; init; }

    /// <summary>
    /// Qoraqalpoqcha nomi
    /// </summary>
    public string? NameKa { get; init; }

    /// <summary>
    /// URL uchun ishlatiladigan qisqa nom. Unikal bo'lishi kerak.
    /// </summary>
    public string Slug { get; init; } = string.Empty;

    /// <summary>
    /// Kategoriya haqida qo'shimcha ma'lumot. Ixtiyoriy maydon.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Kategoriyalarni ma'lum bir tartibda ko'rsatish uchun ishlatiladi.
    /// Kichik raqamlar yuqorida ko'rsatiladi. Manfiy bo'lishi mumkin emas.
    /// </summary>
    public int SortOrder { get; init; }

    /// <summary>
    /// Kategoriya faol yoki faol emasligini ko'rsatadi.
    /// Faol bo'lmagan kategoriyalar odatda foydalanuvchilarga ko'rsatilmaydi va ularga tegishli mahsulotlar ham ko'rsatilmaydi.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Kategoriya uchun parvarish qo'llanmasi talab qilinishi kerakligini ko'rsatır.
    /// Agar true bo'lsa, bu kategoriya uchun parvarish qo'llanmasi yaratish yoki ko'rsatish talab qilinadi.
    /// </summary>
    public bool RequiresCareGuide { get; init; }
}
