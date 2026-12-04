namespace Janus.Application.Contracts.Obligations;

public sealed record PromissoryNoteDetailsDto(
    DateOnly DueOn,
    decimal Amount,
    string CounterpartyName,
    string? SerialNumber,
    byte? PayableStatus,
    byte? ReceivableStatus,
    DateOnly? SettledOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record PromissoryNoteDto(
    Guid ObligationId,
    Guid LedgerId,
    byte Direction,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    PromissoryNoteDetailsDto Note);

public sealed record SettlePromissoryNoteResultDto(
    Guid ObligationId,
    Guid LedgerTransactionId,
    Guid JournalEntryId,
    byte Status,
    decimal Amount,
    string CurrencyCode);