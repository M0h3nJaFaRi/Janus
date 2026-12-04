using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.PromissoryNotes;

public sealed record IssuePayablePromissoryNoteCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<PromissoryNoteDto>;

public sealed record MarkPromissoryNoteDueCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<PromissoryNoteDto>;

public sealed record CancelPayablePromissoryNoteCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<PromissoryNoteDto>;

public sealed record ReturnReceivablePromissoryNoteCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<PromissoryNoteDto>;

public sealed record DefaultPromissoryNoteCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<PromissoryNoteDto>;