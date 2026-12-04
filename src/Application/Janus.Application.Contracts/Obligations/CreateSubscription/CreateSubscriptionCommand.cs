using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateSubscription;

public sealed record CreateSubscriptionCommand(
    Guid LedgerId,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    string ProviderName,
    ushort BillingIntervalDays,
    DateOnly DueOn,
    decimal Amount,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<SubscriptionDto>;