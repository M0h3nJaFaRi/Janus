using Janus.Application.Contracts.Persistence;

namespace Janus.Infrastructure.Persistence.EF.Tenancy;

/// <summary>
/// Default stub: no tenant filter until workspace context is wired.
/// </summary>
public sealed class NullLedgerTenantContext : ILedgerTenantContext
{
    public Guid? LedgerId => null;
}