using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.Subscriptions;

public sealed record ListSubscriptionsQuery(Guid LedgerId) : IQuery<IReadOnlyList<SubscriptionDto>>;

public sealed record GetSubscriptionQuery(Guid LedgerId, Guid ObligationId) : IQuery<SubscriptionDto>;

public sealed record MarkSubscriptionBillingDueCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<SubscriptionDto>;

public sealed record MarkSubscriptionOverdueCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<SubscriptionDto>;

public sealed record CancelSubscriptionCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<SubscriptionDto>;

public sealed record PaySubscriptionCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly PaidOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<PayObligationResultDto>;