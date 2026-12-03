using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Budgeting.MonthLock;

public sealed record GetBudgetMonthLockQuery(Guid LedgerId, Guid PeriodId) : IQuery<BudgetMonthLockDto?>;