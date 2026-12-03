using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;

/// <summary>
/// Persistence port for budget periods.
/// </summary>
public interface IBudgetPeriodRepository
{
    Task<BudgetPeriod?> GetByIdAsync(Guid ledgerId, Guid periodId, CancellationToken cancellationToken = default);

    Task<BudgetPeriod?> GetJalaliMonthAsync(Guid ledgerId, int jalaliYear, int jalaliMonth, CancellationToken cancellationToken = default);

    Task<BudgetPeriod?> GetContainingDateAsync(Guid ledgerId, DateOnly occurredOn, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetPeriod>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetPeriod period, CancellationToken cancellationToken = default);
}