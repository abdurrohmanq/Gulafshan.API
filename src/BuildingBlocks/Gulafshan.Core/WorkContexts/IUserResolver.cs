using System.Security.Claims;

namespace Gulafshan.Core.WorkContexts;

public interface IUserResolver
{
    Guid UserId { get; }
    Guid? CustomerId { get; }
    Guid? SellerId { get; }
    Guid? StoreId { get; }
    string[] Roles { get; }
    bool IsAdmin { get; }
    bool IsAuthenticated { get; }
    string UserName { get; }
    ClaimsPrincipal User { get; }

    /// <summary>Joriy so'rov tili (Accept-Language sarlavhasidan): uz/ru/en/ka.</summary>
    string Language { get; }
}
