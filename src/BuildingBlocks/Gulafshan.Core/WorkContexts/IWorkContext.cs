namespace Gulafshan.Core.WorkContexts;

public interface IWorkContext
{
    Guid UserId { get; }
    Guid? CustomerId { get; }
    Guid? SellerId { get; }
    Guid? StoreId { get; }
    string[] Roles { get; }
    bool IsAdmin { get; }
    bool IsAuthenticated { get; }
    string UserName { get; }
    Guid RequestId { get; }

    /// <summary>Joriy so'rov tili (uz/ru/en/ka) — localizable nomlar uchun.</summary>
    string Language { get; }
}
