using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Repository;

/// <summary>Persistence port for PLT-03 month locks.</summary>
public interface IBudgetMonthLockRepository
{
    Task<BudgetMonthLock?> GetByPeriodIdAsync(Guid ledgerId, Guid budgetPeriodId, CancellationToken cancellationToken = default);

    Task<BudgetMonthLock?> GetForUpdateByPeriodIdAsync(Guid ledgerId, Guid budgetPeriodId, CancellationToken cancellationToken = default);

    Task<BudgetMonthLock?> GetLockedForDateAsync(Guid ledgerId, DateOnly occurredOn, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetMonthLock monthLock, CancellationToken cancellationToken = default);

    Task AddUnlockAuditAsync(BudgetMonthUnlockAudit audit, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetMonthUnlockAudit>> ListUnlockAuditsAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default);
}