namespace Janus.Domain.Models.Core.Aggregate.Obligations.Repository;

/// <summary>Persistence port for obligations.</summary>
public interface IObligationRepository
{
    Task<Obligation?> GetInstallmentPlanByIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<Obligation?> GetInstallmentPlanByIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Obligation>> ListInstallmentPlansAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(Obligation obligation, CancellationToken cancellationToken = default);
}