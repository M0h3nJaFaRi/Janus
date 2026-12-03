using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record ListLedgerRecurringOccurrencesQuery(Guid LedgerId, Guid RuleId)
    : IQuery<IReadOnlyList<LedgerRecurringOccurrenceDto>>;