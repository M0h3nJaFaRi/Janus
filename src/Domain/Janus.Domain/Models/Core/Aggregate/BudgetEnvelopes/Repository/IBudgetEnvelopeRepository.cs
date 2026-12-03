using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;

namespace Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes.Repository;

/// <summary>
/// Persistence port for budget envelopes.
/// </summary>
public interface IBudgetEnvelopeRepository
{
    Task<BudgetEnvelope?> GetByIdAsync(Guid ledgerId, Guid envelopeId, CancellationToken cancellationToken = default);

    Task<BudgetEnvelope?> GetByIdForUpdateAsync(Guid ledgerId, Guid envelopeId, CancellationToken cancellationToken = default);

    Task<BudgetEnvelope?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BudgetEnvelope>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(BudgetEnvelope envelope, CancellationToken cancellationToken = default);
}