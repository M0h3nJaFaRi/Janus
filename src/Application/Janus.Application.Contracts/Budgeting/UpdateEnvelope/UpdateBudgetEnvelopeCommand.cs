using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.UpdateEnvelope;

public sealed record UpdateBudgetEnvelopeCommand(
    Guid LedgerId,
    Guid EnvelopeId,
    string Name,
    Guid? CategoryId,
    int SortOrder,
    Guid IdempotencyId) : IIdempotentCommand<BudgetEnvelopeDto>;