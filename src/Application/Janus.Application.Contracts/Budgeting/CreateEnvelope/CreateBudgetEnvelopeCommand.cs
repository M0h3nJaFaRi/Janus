using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.CreateEnvelope;

public sealed record CreateBudgetEnvelopeCommand(
    Guid LedgerId,
    string Name,
    Guid? CategoryId,
    int SortOrder,
    Guid IdempotencyId) : IIdempotentCommand<BudgetEnvelopeDto>;