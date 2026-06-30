namespace Gulafshan.Core.WorkContexts;

internal sealed class WorkContext : IWorkContext
{
    private readonly IUserResolver _resolver;

    public WorkContext(IUserResolver resolver) => _resolver = resolver;

    public Guid UserId => _resolver.UserId;
    public Guid? CustomerId => _resolver.CustomerId;
    public Guid? SellerId => _resolver.SellerId;
    public Guid? StoreId => _resolver.StoreId;
    public string[] Roles => _resolver.Roles;
    public bool IsAdmin => _resolver.IsAdmin;
    public bool IsAuthenticated => _resolver.IsAuthenticated;
    public string UserName => _resolver.UserName;
    public string Language => _resolver.Language;
    public Guid RequestId { get; } = Guid.NewGuid();
}
