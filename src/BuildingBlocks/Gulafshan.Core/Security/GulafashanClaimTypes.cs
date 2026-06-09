namespace Gulafshan.Core.Security;

// Must match the claim names emitted by Gulafshan.Identity.API (GulafashanClaimTypes there).
public static class GulafashanClaimTypes
{
    public const string CustomerId = "customerId";
    public const string SellerId   = "sellerId";
    public const string StoreId    = "storeId";
}
