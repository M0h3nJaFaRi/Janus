using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreatePromissoryNote;

public sealed record CreatePromissoryNoteRequest(
    ObligationDirectionApi Direction,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    DateOnly DueOn,
    decimal Amount,
    string CounterpartyName,
    string? SerialNumber,
    string? Memo);