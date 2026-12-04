namespace Janus.Application.Contracts.Obligations;

public sealed record ChequeDetailsDto(
    DateOnly DueOn,
    decimal Amount,
    string? SayadId,
    string? BankName,
    string? ChequeNumber,
    Guid? ChequeBookId,
    Guid? ChequeLeafId,
    IssuedChequeStatusApi? IssuedStatus,
    ReceivedChequeStatusApi? ReceivedStatus,
    DateOnly? ClearedOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record IssuedChequeDto(
    Guid ObligationId,
    Guid LedgerId,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    ChequeDetailsDto Cheque);

public sealed record ReceivedChequeDto(
    Guid ObligationId,
    Guid LedgerId,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    ChequeDetailsDto Cheque);

/// <summary>
/// Status is <see cref="IssuedChequeStatusApi"/> or <see cref="ReceivedChequeStatusApi"/> depending on obligation kind.
/// </summary>
public sealed record ClearChequeResultDto(
    Guid ObligationId,
    Guid LedgerTransactionId,
    Guid JournalEntryId,
    byte Status,
    decimal Amount,
    string CurrencyCode);