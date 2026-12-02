using System.Reflection;
using Common.Domain.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Janus.Infrastructure.Persistence.EF.Interceptors;

/// <summary>
/// Converts hard <see cref="EntityState.Deleted"/> to domain soft delete (PLT-02).
/// </summary>
internal sealed class SoftDeleteSaveChangesInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplySoftDeletes(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplySoftDeletes(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void ApplySoftDeletes(DbContext? context)
    {
        if (context is null) return;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State != EntityState.Deleted)
                continue;

            if (!TryGetMarkAsRemoved(entry, out var markAsRemoved))
                continue;

            entry.State = EntityState.Modified;
            markAsRemoved.Invoke(entry.Entity, [null]);
        }
    }

    private static bool TryGetMarkAsRemoved(EntityEntry entry, out MethodInfo markAsRemoved)
    {
        markAsRemoved = null!;

        for (var type = entry.Entity.GetType(); type is not null && type != typeof(object); type = type.BaseType)
        {
            if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Entity<>))
                continue;

            var method = type.GetMethod(
                nameof(Entity<int>.MarkAsRemoved),
                BindingFlags.Public | BindingFlags.Instance,
                binder: null,
                types: [typeof(ulong?)],
                modifiers: null);

            if (method is null)
                return false;

            markAsRemoved = method;
            return true;
        }

        return false;
    }
}