using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record DeleteLedgerRecurringRuleCommand(Guid LedgerId, Guid RuleId, Guid IdempotencyId) : IIdempotentCommand<bool>;