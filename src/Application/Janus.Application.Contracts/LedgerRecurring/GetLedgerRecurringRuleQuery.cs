using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record GetLedgerRecurringRuleQuery(Guid LedgerId, Guid RuleId) : IQuery<LedgerRecurringRuleDto>;