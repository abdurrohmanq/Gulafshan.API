namespace Gulafshan.Client
{
    public interface IGulafshanClient
    {
        Task<Guid> GetCustomerId(Guid userId);

        /// <summary>
        /// Foydalanuvchining <b>Active</b> (admin tasdiqlagan) sotuvchi profili ids'lari.
        /// Sotuvchi yo'q yoki hali Active emas bo'lsa — 404 (HttpRequestException).
        /// Shu sabab muvaffaqiyatli javob = token "Seller" rolini oladi.
        /// </summary>
        Task<(Guid SellerId, Guid StoreId)> GetSellerIds(Guid userId);
    }
}
