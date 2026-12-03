using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.RoundUp;

public sealed record GetBudgetRoundUpRuleQuery(Guid LedgerId) : IQuery<BudgetRoundUpRuleDto>;