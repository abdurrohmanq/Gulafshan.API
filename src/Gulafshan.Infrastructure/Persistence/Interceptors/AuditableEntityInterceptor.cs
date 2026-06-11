using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Gulafshan.Infrastructure.Persistence.Interceptors;

/// <summary>
/// SaveChanges paytida <see cref="AuditableEntity"/> auditi to'ldiradi: yangi entity'ga
/// CreatedAt/CreatedBy + UpdatedAt/UpdatedBy, o'zgartirilganiga UpdatedAt/UpdatedBy.
/// Foydalanuvchi <see cref="IWorkContext"/>'dan; fon amallarida (HTTP konteksti yo'q) UserId bo'sh bo'ladi.
/// </summary>
internal sealed class AuditableEntityInterceptor(IWorkContext workContext) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            ApplyAudit(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
            ApplyAudit(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    private void ApplyAudit(DbContext context)
    {
        var now = DateTimeOffset.UtcNow;
        var userId = workContext.UserId;

        foreach (var entry in context.ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = userId;
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = userId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = userId;
            }
        }
    }
}
