using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record ListLedgerRecurringRulesQuery(Guid LedgerId) : IQuery<IReadOnlyList<LedgerRecurringRuleDto>>;