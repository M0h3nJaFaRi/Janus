using Janus.Application.Contracts.Persistence;

namespace Janus.Infrastructure.UnitTests.Persistence;

internal sealed class FixedLedgerTenantContext(Guid? ledgerId) : ILedgerTenantContext
{
    public Guid? LedgerId { get; } = ledgerId;
}