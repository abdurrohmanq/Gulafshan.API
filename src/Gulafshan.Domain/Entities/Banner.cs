using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities;

/// <summary>
/// Bosh sahifa hero banneri — kategoriyaga bog'lanadi (mahsulotga emas). Admin boshqaradi:
/// jozibador rasm + maqsad kategoriya; bosilganda o'sha kategoriya mahsulotlari ochiladi.
/// </summary>
public sealed class Banner : Entity
{
    private Banner() { }

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    /// <summary>Yuklangan rasm storage path'i (public URL storage.GetPublicUrl orqali).</summary>
    public string ImagePath { get; private set; } = string.Empty;

    /// <summary>Rasm ustida ko'rsatiladigan ixtiyoriy sarlavha (alt/overlay).</summary>
    public string? Title { get; private set; }

    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Banner Create(Guid categoryId, string? title, int sortOrder)
        => new()
        {
            Id = Guid.NewGuid(),
            CategoryId = categoryId,
            Title = title,
            SortOrder = sortOrder,
            IsActive = false, // rasm yuklangач admin faollashtiradi
            CreatedAtUtc = DateTime.UtcNow
        };

    public void SetImage(string imagePath) => ImagePath = imagePath;

    public void Update(Guid categoryId, string? title, bool isActive, int sortOrder)
    {
        CategoryId = categoryId;
        Title = title;
        IsActive = isActive;
        SortOrder = sortOrder;
    }
}
