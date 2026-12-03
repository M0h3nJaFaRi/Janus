using Janus.Domain.Models.Core.Aggregate.BudgetGoals;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;

/// <summary>Persistence port for savings goals.</summary>
public interface IBudgetSavingsGoalRepository
{
    Task<BudgetSavingsGoal?> GetByIdAsync(Guid ledgerId, Guid goalId, CancellationToken cancellationToken = default);

    Task<BudgetSavingsGoal?> GetByIdForUpdateAsync(Guid ledgerId, Guid goalId, CancellationToken cancellationToken = default);

    Task<BudgetSavingsGoal?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default);

    Task<BudgetSavingsGoal?> GetEmergencyFundAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetSavingsGoal>> ListActiveForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetSavingsGoal goal, CancellationToken cancellationToken = default);
}