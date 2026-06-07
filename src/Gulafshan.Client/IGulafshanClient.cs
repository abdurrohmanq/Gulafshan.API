namespace Gulafshan.Client
{
    public interface IGulafshanClient
    {
        Task<Guid> GetCustomerId(Guid userId);
        Task<(Guid SellerId, Guid StoreId)> GetSellerIds(Guid userId);
    }
}
