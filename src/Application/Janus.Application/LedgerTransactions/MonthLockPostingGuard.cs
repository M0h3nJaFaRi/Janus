using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Repository;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.LedgerTransactions;

/// <summary>
/// Application guard for PLT-03 month lock on journal postings.
/// </summary>
internal sealed class MonthLockPostingGuard(
    IBudgetPeriodRepository periods,
    IBudgetMonthLockRepository monthLocks)
{
    public async Task EnsureAllowsPostingAsync(Guid ledgerId, DateOnly occurredOn, CancellationToken cancellationToken)
    {
        var period = await periods.GetContainingDateAsync(ledgerId, occurredOn, cancellationToken).ConfigureAwait(false);
        if (period is null)
            return;

        var monthLock = await monthLocks.GetByPeriodIdAsync(ledgerId, period.Id, cancellationToken).ConfigureAwait(false);
        MonthLockPostingPolicy.EnsureAllowsPosting(period, monthLock, occurredOn);
    }
}