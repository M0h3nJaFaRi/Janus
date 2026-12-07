using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Events;

/// <summary>Raised when ledger budget settings are soft-deleted.</summary>
public sealed record BudgetLedgerSettingsDeletedEvent(Guid LedgerId, Guid SettingsId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);