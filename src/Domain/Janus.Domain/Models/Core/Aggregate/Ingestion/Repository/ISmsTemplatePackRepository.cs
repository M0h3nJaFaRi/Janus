using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

/// <summary>Platform SMS template pack persistence (ING-02).</summary>
public interface ISmsTemplatePackRepository
{
    Task<SmsTemplatePack?> GetByVersionLabelAsync(string packKey, string versionLabel, CancellationToken cancellationToken = default);

    Task<SmsTemplatePack?> GetLatestPublishedAsync(string packKey, CancellationToken cancellationToken = default);

    Task AddAsync(SmsTemplatePack pack, CancellationToken cancellationToken = default);
}