namespace Gulafshan.Application.Common.Interfaces;

/// <summary>
/// Qidiruv indeksini boshqarish (admin). Indexni to'g'ri mapping bilan qayta yaratadi va
/// barcha mahsulotlarni qayta indexlaydi — mapping o'zgargan yoki index buzilgan holatlar uchun.
/// </summary>
public interface IProductSearchAdmin
{
    Task ReindexAllAsync(CancellationToken cancellationToken);
}
