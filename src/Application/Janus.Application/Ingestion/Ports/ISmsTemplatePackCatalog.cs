using Janus.Domain.Models.Core.Aggregate.Ingestion;

namespace Janus.Application.Ingestion.Ports;

/// <summary>Reads published SMS template packs (ING-02).</summary>
public interface ISmsTemplatePackCatalog
{
    Task<SmsTemplatePack?> GetLatestAsync(string packKey, CancellationToken cancellationToken = default);

    Task<SmsTemplatePack?> GetByVersionAsync(string packKey, string versionLabel, CancellationToken cancellationToken = default);
}