using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Budgeting.MonthLock;

public sealed record ListBudgetMonthUnlockAuditsQuery(Guid LedgerId, Guid PeriodId)
    : IQuery<IReadOnlyList<BudgetMonthUnlockAuditDto>>;