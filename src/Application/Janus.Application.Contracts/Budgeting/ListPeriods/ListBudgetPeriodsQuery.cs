using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.ListPeriods;

public sealed record ListBudgetPeriodsQuery(Guid LedgerId) : IQuery<IReadOnlyList<BudgetPeriodSummaryDto>>;