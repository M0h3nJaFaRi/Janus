namespace Janus.Application.Contracts.Obligations.CreateSubscription;

public sealed record CreateSubscriptionRequest(
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    string ProviderName,
    ushort BillingIntervalDays,
    DateOnly DueOn,
    decimal Amount,
    string? Memo);