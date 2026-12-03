using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed record ResumeLedgerRecurringRuleCommand(Guid LedgerId, Guid RuleId, Guid IdempotencyId) : IIdempotentCommand<LedgerRecurringRuleDto>;