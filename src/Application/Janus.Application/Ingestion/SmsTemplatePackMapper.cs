using Janus.Application.Contracts.Ingestion.SmsTemplates;
using Janus.Application.Contracts.Ingestion.SmsTemplates.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Application.Ingestion;

internal static class SmsTemplatePackMapper
{
    public static SmsTemplatePackDto ToDto(SmsTemplatePack pack)
    {
        var patterns = pack.Patterns
            .OrderBy(p => p.SortOrder)
            .Select(ToDto)
            .ToList();

        return new SmsTemplatePackDto(
            pack.Id,
            pack.PackKey,
            pack.VersionLabel,
            pack.PublishedAtUtc,
            patterns);
    }

    private static SmsTemplatePatternDto ToDto(SmsTemplatePattern pattern) =>
        new(
            pattern.Id,
            pattern.BankCode,
            ToApi(pattern.MessageKind),
            pattern.Pattern,
            SmsTemplateBundledPackFactory.ParseNamedGroupsJson(pattern.NamedGroupsJson),
            pattern.SortOrder);

    private static SmsBankMessageKindApi ToApi(SmsBankMessageKind kind) =>
        kind switch
        {
            SmsBankMessageKind.Withdrawal => SmsBankMessageKindApi.Withdrawal,
            SmsBankMessageKind.Deposit => SmsBankMessageKindApi.Deposit,
            SmsBankMessageKind.Purchase => SmsBankMessageKindApi.Purchase,
            SmsBankMessageKind.Transfer => SmsBankMessageKindApi.Transfer,
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
}