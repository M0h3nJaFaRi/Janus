using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class SmsTemplatePackRepository(JanusDbContext dbContext) : ISmsTemplatePackRepository
{
    private static IQueryable<SmsTemplatePack> WithGraph(IQueryable<SmsTemplatePack> query) =>
        query.Include("_patterns._samples");

    public Task<SmsTemplatePack?> GetByVersionLabelAsync(
        string packKey,
        string versionLabel,
        CancellationToken cancellationToken = default) =>
        WithGraph(dbContext.SmsTemplatePacks.AsNoTracking())
            .Where(p => p.PackKey == packKey && p.VersionLabel == versionLabel)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<SmsTemplatePack?> GetLatestPublishedAsync(string packKey, CancellationToken cancellationToken = default) =>
        WithGraph(dbContext.SmsTemplatePacks.AsNoTracking())
            .Where(p => p.PackKey == packKey)
            .OrderByDescending(p => p.PublishedAtUtc)
            .ThenByDescending(p => p.VersionLabel)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(SmsTemplatePack pack, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pack);
        await dbContext.SmsTemplatePacks.AddAsync(pack, cancellationToken).ConfigureAwait(false);
    }
}