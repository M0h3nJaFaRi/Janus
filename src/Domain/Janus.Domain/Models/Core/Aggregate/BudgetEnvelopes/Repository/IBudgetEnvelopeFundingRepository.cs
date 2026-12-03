using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;

/// <summary>
/// Persistence port for per-period envelope funding.
/// </summary>
public interface IBudgetEnvelopeFundingRepository
{
    Task<BudgetEnvelopeFunding?> GetForPeriodAndEnvelopeForUpdateAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid budgetEnvelopeId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetEnvelopeFunding>> ListForPeriodAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default);

    Task AddAsync(BudgetEnvelopeFunding funding, CancellationToken cancellationToken = default);
}