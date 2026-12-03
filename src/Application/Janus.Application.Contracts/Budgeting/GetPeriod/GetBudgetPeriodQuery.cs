using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.GetPeriod;

public sealed record GetBudgetPeriodQuery(Guid LedgerId, Guid PeriodId) : IQuery<BudgetPeriodDto>;