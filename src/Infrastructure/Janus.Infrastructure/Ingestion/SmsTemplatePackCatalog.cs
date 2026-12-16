using Janus.Application.Ingestion;
using Janus.Application.Ingestion.Ports;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;

namespace Janus.Infrastructure.Ingestion;

internal sealed class SmsTemplatePackCatalog(ISmsTemplatePackRepository repository) : ISmsTemplatePackCatalog
{
    public async Task<SmsTemplatePack?> GetLatestAsync(string packKey, CancellationToken cancellationToken = default)
    {
        var fromDb = await repository.GetLatestPublishedAsync(packKey, cancellationToken).ConfigureAwait(false);
        return fromDb ?? GetBundledFallback(packKey);
    }

    public async Task<SmsTemplatePack?> GetByVersionAsync(
        string packKey,
        string versionLabel,
        CancellationToken cancellationToken = default)
    {
        var fromDb = await repository.GetByVersionLabelAsync(packKey, versionLabel, cancellationToken).ConfigureAwait(false);
        if (fromDb is not null)
            return fromDb;

        return MatchesBundled(packKey, versionLabel) ? SmsTemplateBundledPackFactory.CreateV1() : null;
    }

    private static SmsTemplatePack? GetBundledFallback(string packKey) =>
        MatchesBundled(packKey, SmsTemplateBundledPackFactory.DefaultVersionLabel)
            ? SmsTemplateBundledPackFactory.CreateV1()
            : null;

    private static bool MatchesBundled(string packKey, string versionLabel) =>
        string.Equals(packKey, SmsTemplateBundledPackFactory.DefaultPackKey, StringComparison.OrdinalIgnoreCase)
        && string.Equals(versionLabel, SmsTemplateBundledPackFactory.DefaultVersionLabel, StringComparison.Ordinal);
}