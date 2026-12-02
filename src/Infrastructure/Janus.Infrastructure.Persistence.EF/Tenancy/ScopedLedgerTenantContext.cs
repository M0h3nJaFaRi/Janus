using Janus.Application.Contracts.Persistence;

namespace Janus.Infrastructure.Persistence.EF.Tenancy;

/// <summary>
/// Per-request mutable ledger scope for EF global filters.
/// </summary>
public sealed class ScopedLedgerTenantContext : IScopedLedgerTenantContext
{
    public Guid? LedgerId { get; set; }
}