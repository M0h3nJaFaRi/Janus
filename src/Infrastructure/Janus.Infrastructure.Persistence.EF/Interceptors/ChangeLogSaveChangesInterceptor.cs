using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Janus.Infrastructure.Persistence.EF.Interceptors;

/// <summary>
/// ADR 0005: per-ledger monotonic <c>change_log.seq</c> (allocator wired in S4+).
/// </summary>
internal sealed class ChangeLogSaveChangesInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        // Skeleton: sequence allocation uses SELECT FOR UPDATE on ledger counter in a later slice.
        return base.SavingChanges(eventData, result);
    }
}