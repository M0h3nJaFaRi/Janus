using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.PromissoryNotes;

public sealed record SettlePromissoryNoteCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly SettledOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<SettlePromissoryNoteResultDto>;