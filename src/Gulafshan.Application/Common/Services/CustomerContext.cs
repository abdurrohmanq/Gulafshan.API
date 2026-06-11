using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Common.Services;

/// <summary>
/// <see cref="ICustomerContext"/> implementatsiyasi — UserId bo'yicha Customer.Id'ni
/// DB'dan o'qiydi (UserId unique-indeksli, ~1ms) va so'rov davomida keshlaydi.
/// Scoped: har HTTP so'rov uchun bir marta hal qilinadi.
/// </summary>
internal sealed class CustomerContext(
    IApplicationDbContext db,
    IWorkContext workContext) : ICustomerContext
{
    private Guid? _cachedCustomerId;
    private bool _resolved;

    public async Task<Guid?> GetCustomerIdAsync(CancellationToken cancellationToken)
    {
        if (_resolved)
            return _cachedCustomerId;

        var userId = workContext.UserId;
        if (userId != Guid.Empty)
        {
            _cachedCustomerId = await db.Customers
                .AsNoTracking()
                .Where(c => c.UserId == userId)
                .Select(c => (Guid?)c.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        _resolved = true;
        return _cachedCustomerId;
    }
}
