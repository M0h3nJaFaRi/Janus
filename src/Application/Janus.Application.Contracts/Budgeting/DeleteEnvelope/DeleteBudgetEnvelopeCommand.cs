using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.DeleteEnvelope;

public sealed record DeleteBudgetEnvelopeCommand(
    Guid LedgerId,
    Guid EnvelopeId,
    Guid IdempotencyId) : IIdempotentCommand<bool>;