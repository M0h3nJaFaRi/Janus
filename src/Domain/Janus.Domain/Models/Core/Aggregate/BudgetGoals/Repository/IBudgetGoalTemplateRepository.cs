using Janus.Domain.Models.Core.Aggregate.BudgetGoals;

namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;

/// <summary>Persistence port for goal templates.</summary>
public interface IBudgetGoalTemplateRepository
{
    Task<BudgetGoalTemplate?> GetByIdAsync(Guid ledgerId, Guid templateId, CancellationToken cancellationToken = default);

    Task<BudgetGoalTemplate?> GetByIdForUpdateAsync(Guid ledgerId, Guid templateId, CancellationToken cancellationToken = default);

    Task<BudgetGoalTemplate?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetGoalTemplate>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetGoalTemplate template, CancellationToken cancellationToken = default);
}