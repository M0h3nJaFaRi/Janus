using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class IngestionRuleExecutionRepository(JanusDbContext dbContext) : IIngestionRuleExecutionRepository
{
    public async Task AddAsync(IngestionRuleExecution execution, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(execution);
        await dbContext.IngestionRuleExecutions.AddAsync(execution, cancellationToken).ConfigureAwait(false);
    }
}