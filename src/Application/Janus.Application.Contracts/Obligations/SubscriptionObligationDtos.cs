namespace Janus.Application.Contracts.Obligations;

public sealed record SubscriptionDetailsDto(
    string ProviderName,
    int BillingIntervalDays,
    DateOnly DueOn,
    decimal Amount,
    SubscriptionStatusApi Status,
    DateOnly? PaidOn,
    Guid? JournalEntryId,
    Guid? LedgerTransactionId);

public sealed record SubscriptionDto(
    Guid ObligationId,
    Guid LedgerId,
    string Title,
    string? Memo,
    ulong ObligationAccountId,
    string CurrencyCode,
    SubscriptionDetailsDto Subscription);