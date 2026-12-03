using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Repository;

/// <summary>Persistence port for recurring occurrences.</summary>
public interface ILedgerRecurringOccurrenceRepository
{
    Task<LedgerRecurringOccurrence?> GetByIdAsync(Guid ledgerId, Guid occurrenceId, CancellationToken cancellationToken = default);

    Task<LedgerRecurringOccurrence?> GetByIdForUpdateAsync(Guid ledgerId, Guid occurrenceId, CancellationToken cancellationToken = default);

    Task<LedgerRecurringOccurrence?> GetByRuleAndDateAsync(Guid ledgerId, Guid ruleId, DateOnly scheduledOn, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerRecurringOccurrence>> ListForRuleAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerRecurringOccurrence>> ListDuePendingAsync(DateOnly inclusiveThrough, CancellationToken cancellationToken = default);

    Task AddAsync(LedgerRecurringOccurrence occurrence, CancellationToken cancellationToken = default);

    /// <summary>Adds when no row exists for rule+date; returns false on duplicate.</summary>
    Task<bool> TryAddPendingAsync(LedgerRecurringOccurrence occurrence, CancellationToken cancellationToken = default);
}