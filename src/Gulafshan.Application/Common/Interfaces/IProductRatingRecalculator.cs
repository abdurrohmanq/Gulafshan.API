namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Mahsulotning o'rtacha reytingi va sharhlar sonini tasdiqlangan sharhlardan qayta
/// hisoblaydi. Product'ni tracked yuklaydi va ApplyRating chaqiradi (caller SaveChanges qiladi).
/// </summary>
public interface IProductRatingRecalculator
{
    Task RecalculateAsync(Guid productId, CancellationToken cancellationToken);
}
