using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreatePromissoryNote;

public sealed record CreatePromissoryNoteCommand(
    Guid LedgerId,
    ObligationDirectionApi Direction,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    DateOnly DueOn,
    decimal Amount,
    string CounterpartyName,
    string? SerialNumber,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<PromissoryNoteDto>;