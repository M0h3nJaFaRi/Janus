using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings.Events;

/// <summary>Raised when ledger budget settings are created.</summary>
public sealed record BudgetLedgerSettingsCreatedEvent(Guid LedgerId, Guid SettingsId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);