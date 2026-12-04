namespace Janus.Application.Contracts.Obligations;

public sealed record PayObligationRequest(DateOnly PaidOn, ulong LiquidAccountId, string? Memo);

/// <summary>
/// <see cref="Status"/> uses the paid-state value of the underlying obligation status enum
/// (<see cref="UtilityBillStatusApi"/>, <see cref="SubscriptionStatusApi"/>, or <see cref="InsurancePolicyStatusApi"/>).
/// </summary>
public sealed record PayObligationResultDto(
    Guid ObligationId,
    Guid LedgerTransactionId,
    Guid JournalEntryId,
    byte Status,
    decimal Amount,
    string CurrencyCode);