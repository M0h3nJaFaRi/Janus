using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ingestion.SmsTemplates;
using Janus.Application.Ingestion.Ports;

namespace Janus.Application.Ingestion;

internal sealed class GetLatestSmsTemplatePackQueryHandler(ISmsTemplatePackCatalog catalog)
    : IQueryHandler<GetLatestSmsTemplatePackQuery, SmsTemplatePackDto>
{
    public async Task<SmsTemplatePackDto> HandleAsync(GetLatestSmsTemplatePackQuery request, CancellationToken cancellationToken)
    {
        var packKey = string.IsNullOrWhiteSpace(request.PackKey)
            ? SmsTemplateBundledPackFactory.DefaultPackKey
            : request.PackKey.Trim();

        var pack = await catalog.GetLatestAsync(packKey, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("SmsTemplatePack", packKey);

        return SmsTemplatePackMapper.ToDto(pack);
    }
}

internal sealed class GetSmsTemplatePackByVersionQueryHandler(ISmsTemplatePackCatalog catalog)
    : IQueryHandler<GetSmsTemplatePackByVersionQuery, SmsTemplatePackDto>
{
    public async Task<SmsTemplatePackDto> HandleAsync(GetSmsTemplatePackByVersionQuery request, CancellationToken cancellationToken)
    {
        var packKey = string.IsNullOrWhiteSpace(request.PackKey)
            ? SmsTemplateBundledPackFactory.DefaultPackKey
            : request.PackKey.Trim();

        var pack = await catalog.GetByVersionAsync(packKey, request.VersionLabel.Trim(), cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("SmsTemplatePack", $"{packKey}@{request.VersionLabel}");

        return SmsTemplatePackMapper.ToDto(pack);
    }
}