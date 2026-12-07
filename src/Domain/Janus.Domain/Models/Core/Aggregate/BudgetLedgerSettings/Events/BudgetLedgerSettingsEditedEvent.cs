using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Events;

/// <summary>Raised when ledger budget settings are edited.</summary>
public sealed record BudgetLedgerSettingsEditedEvent(Guid LedgerId, Guid SettingsId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);