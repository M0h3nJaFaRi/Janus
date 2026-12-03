using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Repository;

/// <summary>Persistence port for recurring rules.</summary>
public interface ILedgerRecurringRuleRepository
{
    Task<LedgerRecurringRule?> GetByIdAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default);

    Task<LedgerRecurringRule?> GetByIdForUpdateAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerRecurringRule>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerRecurringRule>> ListActiveForMaterializationAsync(CancellationToken cancellationToken = default);

    Task AddAsync(LedgerRecurringRule rule, CancellationToken cancellationToken = default);
}