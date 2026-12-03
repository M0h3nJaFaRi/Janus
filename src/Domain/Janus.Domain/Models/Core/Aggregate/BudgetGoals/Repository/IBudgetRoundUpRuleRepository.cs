using Janus.Domain.Models.Core.Aggregate.BudgetGoals;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;

/// <summary>Persistence port for round-up settings.</summary>
public interface IBudgetRoundUpRuleRepository
{
    Task<BudgetRoundUpRule?> GetByLedgerIdAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<BudgetRoundUpRule?> GetByLedgerIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetRoundUpRule rule, CancellationToken cancellationToken = default);
}