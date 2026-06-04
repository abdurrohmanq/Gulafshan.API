using System.Security.Claims;

namespace Gulafshan.Core.Security;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal? principal)
    {
        var claim = principal?.FindFirst(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim?.Value, out var id) ? id : null;
    }

    public static Guid? GetCustomerId(this ClaimsPrincipal? principal)
    {
        var claim = principal?.FindFirst(GulafashanClaimTypes.CustomerId);
        return Guid.TryParse(claim?.Value, out var id) ? id : null;
    }

    public static Guid? GetSellerId(this ClaimsPrincipal? principal)
    {
        var claim = principal?.FindFirst(GulafashanClaimTypes.SellerId);
        return Guid.TryParse(claim?.Value, out var id) ? id : null;
    }

    public static Guid? GetStoreId(this ClaimsPrincipal? principal)
    {
        var claim = principal?.FindFirst(GulafashanClaimTypes.StoreId);
        return Guid.TryParse(claim?.Value, out var id) ? id : null;
    }

    public static string[] GetRoles(this ClaimsPrincipal? principal)
        => principal?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray() ?? [];
}
