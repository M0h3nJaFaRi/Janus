using Janus.Application.Contracts.Accounts.Enums;
using Janus.Application.Contracts.LedgerCredit;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;
using Janus.Application.Contracts.Budgeting.MonthLock;
using Janus.Application.Contracts.Budgeting.MonthLock.Enums;

namespace Janus.Application.LedgerCredit;

internal static class CreditMapping
{
    public static LedgerLiabilityProfileDto ToDto(this LedgerLiabilityProfile profile) =>
        new(
            profile.Id,
            profile.LedgerId,
            profile.AccountId,
            (LiabilityAccountKindApi)profile.Kind,
            profile.PaymentReserveEnvelopeId,
            profile.FeesInterestCategoryId);

    public static BudgetMonthLockDto ToDto(this BudgetMonthLock monthLock) =>
        new(
            monthLock.Id,
            monthLock.LedgerId,
            monthLock.BudgetPeriodId,
            (BudgetMonthLockStatusApi)monthLock.Status,
            monthLock.LockedAtUtc,
            monthLock.UnlockedAtUtc);

    public static BudgetMonthUnlockAuditDto ToDto(this BudgetMonthUnlockAudit audit) =>
        new(audit.Id, audit.BudgetPeriodId, audit.Reason, audit.UnlockedAtUtc);
}