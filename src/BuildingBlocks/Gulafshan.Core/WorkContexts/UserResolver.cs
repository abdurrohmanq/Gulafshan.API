using System.Security.Claims;
using Gulafshan.Core.Constants;
using Gulafshan.Core.Security;
using Microsoft.AspNetCore.Http;

namespace Gulafshan.Core.WorkContexts;

internal sealed class UserResolver : IUserResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserResolver(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public ClaimsPrincipal User => Principal ?? new ClaimsPrincipal();
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;
    public bool IsAdmin =>
        Roles.Contains(GulafashanRoles.Admin, StringComparer.OrdinalIgnoreCase)
        || Roles.Contains(GulafashanRoles.SuperAdmin, StringComparer.OrdinalIgnoreCase);
    public string UserName => Principal?.Identity?.Name ?? string.Empty;
    public Guid UserId => Principal?.GetUserId() ?? Guid.Empty;
    public Guid? CustomerId => Principal?.GetCustomerId();
    public Guid? SellerId => Principal?.GetSellerId();
    public Guid? StoreId => Principal?.GetStoreId();
    public string[] Roles => Principal?.GetRoles() ?? [];

    public string Language =>
        AppLanguages.Normalize(_httpContextAccessor.HttpContext?.Request.Headers.AcceptLanguage.ToString());
}
