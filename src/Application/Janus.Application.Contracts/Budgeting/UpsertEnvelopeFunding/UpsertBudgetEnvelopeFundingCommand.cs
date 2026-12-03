using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.UpsertEnvelopeFunding;

public sealed record UpsertBudgetEnvelopeFundingCommand(
    Guid LedgerId,
    Guid PeriodId,
    Guid EnvelopeId,
    decimal AssignedAmount,
    Guid IdempotencyId) : IIdempotentCommand<BudgetEnvelopeFundingDto>;