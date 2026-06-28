using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;

namespace Gulafshan.Domain.Entities;

/// <summary>
/// Foydalanuvchiga (recipient) yo'naltirilgan in-app xabar. Generic — har turdagi
/// hodisa uchun (sotuvchi arizasi, buyurtma, savol va h.k.) ishlatiladi.
/// </summary>
public sealed class Notification : Entity
{
    private Notification() { }

    public Guid RecipientUserId { get; private set; }
    public NotificationType Type { get; private set; }

    /// <summary>Til-neytral fallback matn (o'zbekcha). UI matnni `Type`+`Data` orqali tarjima qiladi.</summary>
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;

    /// <summary>
    /// Tarjima uchun parametrlar (JSON, masalan {"storeName":"Green House"}). Frontend
    /// `notif.t.{Type}.title/body` kalitlariga shu qiymatlarni qo'yib joriy tilda render qiladi.
    /// </summary>
    public string? Data { get; private set; }

    public string? ActionUrl { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ReadAtUtc { get; private set; }

    public static Notification Create(
        Guid recipientUserId,
        NotificationType type,
        string title,
        string message,
        string? actionUrl = null,
        Guid? relatedEntityId = null,
        string? data = null)
        => new()
        {
            Id = Guid.NewGuid(),
            RecipientUserId = recipientUserId,
            Type = type,
            Title = title,
            Message = message,
            Data = data,
            ActionUrl = actionUrl,
            RelatedEntityId = relatedEntityId,
            IsRead = false,
            CreatedAtUtc = DateTime.UtcNow
        };

    public void MarkAsRead()
    {
        if (IsRead) return;
        IsRead = true;
        ReadAtUtc = DateTime.UtcNow;
    }
}
