using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.Events;

public sealed record LedgerInvitationExpiredEvent(Guid LedgerId, Guid InvitationId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);