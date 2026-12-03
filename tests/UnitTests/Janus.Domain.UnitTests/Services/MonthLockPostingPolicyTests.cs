using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class MonthLockPostingPolicyTests
{
  [Fact]
  public void EnsureAllowsPosting_when_locked_and_date_in_period_throws()
  {
    var periodId = Guid.CreateVersion7();
    var ledgerId = Guid.CreateVersion7();
    var period = BudgetPeriod.CreateJalaliMonth(periodId, ledgerId, 1403, 1);
    var monthLock = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), ledgerId, periodId);
    monthLock.Lock();

    Assert.Throws<InvalidOperationException>(() =>
      MonthLockPostingPolicy.EnsureAllowsPosting(period, monthLock, period.StartOn));
  }

  [Fact]
  public void EnsureAllowsPosting_when_unlocked_allows_posting_in_period()
  {
    var periodId = Guid.CreateVersion7();
    var ledgerId = Guid.CreateVersion7();
    var period = BudgetPeriod.CreateJalaliMonth(periodId, ledgerId, 1403, 1);
    var monthLock = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), ledgerId, periodId);

    var ex = Record.Exception(() =>
      MonthLockPostingPolicy.EnsureAllowsPosting(period, monthLock, period.StartOn));

    Assert.Null(ex);
  }

  [Fact]
  public void EnsureAllowsPosting_when_locked_rejects_under_parallel_checks()
  {
    var periodId = Guid.CreateVersion7();
    var ledgerId = Guid.CreateVersion7();
    var period = BudgetPeriod.CreateJalaliMonth(periodId, ledgerId, 1403, 2);
    var monthLock = BudgetMonthLock.CreateOpen(Guid.CreateVersion7(), ledgerId, periodId);
    monthLock.Lock();

    var outcomes = new int[64];
    Parallel.For(0, outcomes.Length, i =>
    {
      try
      {
        MonthLockPostingPolicy.EnsureAllowsPosting(period, monthLock, period.StartOn);
        outcomes[i] = 0;
      }
      catch (InvalidOperationException)
      {
        outcomes[i] = 1;
      }
    });

    Assert.All(outcomes, o => Assert.Equal(1, o));
  }
}