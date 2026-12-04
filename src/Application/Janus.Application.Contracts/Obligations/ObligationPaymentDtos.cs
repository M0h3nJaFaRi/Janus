namespace Janus.Application.Contracts.Obligations;

public sealed record PayObligationRequest(DateOnly PaidOn, ulong LiquidAccountId, string? Memo);

public sealed record PayObligationResultDto(
    Guid ObligationId,
    Guid LedgerTransactionId,
    Guid JournalEntryId,
    byte Status,
    decimal Amount,
    string CurrencyCode);