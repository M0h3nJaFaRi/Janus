using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Budgeting.GetProgress;

public sealed record GetBudgetPeriodProgressQuery(Guid LedgerId, Guid PeriodId) : IQuery<BudgetPeriodProgressDto>;