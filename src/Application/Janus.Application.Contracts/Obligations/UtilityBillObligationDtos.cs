namespace Janus.Application.Contracts.Obligations;

public sealed record UtilityBillDetailsDto(
    string ProviderName,
    string BillId,
    string PaymentId,
    DateOnly DueOn,
    decimal Amount,
    UtilityBillStatusApi Status,
    DateOnly? PaidOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record UtilityBillDto(
    Guid ObligationId,
    Guid LedgerId,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    UtilityBillDetailsDto Bill);