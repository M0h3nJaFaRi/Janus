using Janus.Infrastructure.Persistence.EF.DbContexts;
using Janus.Infrastructure.Persistence.EF.Sync;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Janus.Infrastructure.Persistence.EF.Interceptors;

/// <summary>
/// ADR 0005: per-ledger monotonic <c>change_log.seq</c>.
/// </summary>
internal sealed class ChangeLogSaveChangesInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is JanusDbContext db)
            ChangeLogAppender.AppendAsync(db, CancellationToken.None).GetAwaiter().GetResult();

        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is JanusDbContext db)
            await ChangeLogAppender.AppendAsync(db, cancellationToken).ConfigureAwait(false);

        return await base.SavingChangesAsync(eventData, result, cancellationToken).ConfigureAwait(false);
    }
}