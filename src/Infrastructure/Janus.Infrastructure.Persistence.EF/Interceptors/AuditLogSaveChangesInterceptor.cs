using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Janus.Infrastructure.Persistence.EF.Interceptors;

/// <summary>
/// ADR 0005: append-only <c>audit_log</c> on mutating writes (full payload wiring in S4+).
/// </summary>
internal sealed class AuditLogSaveChangesInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        // Skeleton: audit rows are written by application services or completed interceptor in a later slice.
        return base.SavingChanges(eventData, result);
    }
}