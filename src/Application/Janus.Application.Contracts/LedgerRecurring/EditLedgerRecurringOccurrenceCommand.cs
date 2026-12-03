using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record EditLedgerRecurringOccurrenceCommand(
    Guid LedgerId,
    Guid OccurrenceId,
    decimal? AmountOverride,
    DateOnly? OccurredOnOverride,
    string? MemoOverride,
    Guid IdempotencyId) : IIdempotentCommand<LedgerRecurringOccurrenceDto>;