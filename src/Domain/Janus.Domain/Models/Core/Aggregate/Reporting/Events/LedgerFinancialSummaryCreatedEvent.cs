using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Reporting.Events;

public sealed record LedgerFinancialSummaryCreatedEvent(Guid LedgerId, Guid SummaryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);