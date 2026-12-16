using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

public interface IIngestionAnomalyFlagRepository
{
    Task<IngestionAnomalyFlag?> GetOpenDuplicateAsync(
        Guid ledgerId,
        Guid targetTransactionId,
        Guid relatedTransactionId,
        CancellationToken cancellationToken = default);

    Task<IngestionAnomalyFlag?> GetOpenCategoryAnomalyAsync(
        Guid ledgerId,
        Guid targetTransactionId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IngestionAnomalyFlag>> ListOpenAsync(Guid ledgerId, CancellationToken cancellationToken = default);

    Task AddAsync(IngestionAnomalyFlag flag, CancellationToken cancellationToken = default);

    Task<IngestionAnomalyFlag?> GetByIdForUpdateAsync(Guid ledgerId, Guid flagId, CancellationToken cancellationToken = default);
}