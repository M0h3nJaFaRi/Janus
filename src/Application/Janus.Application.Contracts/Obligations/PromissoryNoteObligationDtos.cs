namespace Janus.Application.Contracts.Obligations;

public sealed record PromissoryNoteDetailsDto(
    DateOnly DueOn,
    decimal Amount,
    string CounterpartyName,
    string? SerialNumber,
    PayablePromissoryNoteStatusApi? PayableStatus,
    ReceivablePromissoryNoteStatusApi? ReceivableStatus,
    DateOnly? SettledOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record PromissoryNoteDto(
    Guid ObligationId,
    Guid LedgerId,
    ObligationDirectionApi Direction,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    PromissoryNoteDetailsDto Note);

/// <summary>
/// Status is payable or receivable promissory-note enum depending on obligation direction.
/// </summary>
public sealed record SettlePromissoryNoteResultDto(
    Guid ObligationId,
    Guid LedgerTransactionId,
    Guid JournalEntryId,
    byte Status,
    decimal Amount,
    string CurrencyCode);