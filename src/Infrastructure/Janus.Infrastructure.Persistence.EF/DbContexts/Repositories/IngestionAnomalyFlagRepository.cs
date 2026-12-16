using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class IngestionAnomalyFlagRepository(JanusDbContext dbContext) : IIngestionAnomalyFlagRepository
{
    public Task<IngestionAnomalyFlag?> GetOpenDuplicateAsync(
        Guid ledgerId,
        Guid targetTransactionId,
        Guid relatedTransactionId,
        CancellationToken cancellationToken = default) =>
        dbContext.IngestionAnomalyFlags.AsNoTracking()
            .FirstOrDefaultAsync(
                f => f.LedgerId == ledgerId
                     && f.TargetTransactionId == targetTransactionId
                     && f.RelatedTransactionId == relatedTransactionId
                     && f.Kind == AnomalyFlagKind.DuplicateTransaction
                     && f.Status == AnomalyFlagStatus.Open,
                cancellationToken);

    public Task<IngestionAnomalyFlag?> GetOpenCategoryAnomalyAsync(
        Guid ledgerId,
        Guid targetTransactionId,
        CancellationToken cancellationToken = default) =>
        dbContext.IngestionAnomalyFlags.AsNoTracking()
            .FirstOrDefaultAsync(
                f => f.LedgerId == ledgerId
                     && f.TargetTransactionId == targetTransactionId
                     && f.Kind == AnomalyFlagKind.CategoryAmount
                     && f.Status == AnomalyFlagStatus.Open,
                cancellationToken);

    public async Task<IReadOnlyList<IngestionAnomalyFlag>> ListOpenAsync(
        Guid ledgerId,
        CancellationToken cancellationToken = default) =>
        await dbContext.IngestionAnomalyFlags.AsNoTracking()
            .Where(f => f.LedgerId == ledgerId && f.Status == AnomalyFlagStatus.Open)
            .OrderByDescending(f => f.DetectedAtUtc)
            .ThenBy(f => f.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(IngestionAnomalyFlag flag, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(flag);
        await dbContext.IngestionAnomalyFlags.AddAsync(flag, cancellationToken).ConfigureAwait(false);
    }

    public Task<IngestionAnomalyFlag?> GetByIdForUpdateAsync(
        Guid ledgerId,
        Guid flagId,
        CancellationToken cancellationToken = default) =>
        dbContext.IngestionAnomalyFlags
            .FirstOrDefaultAsync(f => f.LedgerId == ledgerId && f.Id == flagId, cancellationToken);
}