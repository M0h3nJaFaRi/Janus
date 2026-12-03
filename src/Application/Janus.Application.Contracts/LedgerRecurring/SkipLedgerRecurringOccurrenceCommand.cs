using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record SkipLedgerRecurringOccurrenceCommand(Guid LedgerId, Guid OccurrenceId, Guid IdempotencyId)
    : IIdempotentCommand<LedgerRecurringOccurrenceDto>;