using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

/// <summary>Ledger ingestion rule persistence.</summary>
public interface IIngestionRuleRepository
{
    Task<IngestionRule?> GetByIdAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IngestionRule>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(IngestionRule rule, CancellationToken cancellationToken = default);

    Task<IngestionRule?> GetByIdForUpdateAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default);
}