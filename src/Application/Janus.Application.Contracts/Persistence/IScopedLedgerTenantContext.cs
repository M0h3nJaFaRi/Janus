namespace Janus.Application.Contracts.Persistence;

/// <summary>
/// Mutable per-request ledger tenant scope (HTTP adapters set this from route data).
/// </summary>
public interface IScopedLedgerTenantContext : ILedgerTenantContext
{
    /// <summary>
    /// Sets or clears the active ledger scope.
    /// </summary>
    new Guid? LedgerId { get; set; }
}