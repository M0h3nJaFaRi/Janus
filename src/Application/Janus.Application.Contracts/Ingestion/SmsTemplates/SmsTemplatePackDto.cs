using Janus.Application.Contracts.Ingestion.SmsTemplates.Enums;

namespace Janus.Application.Contracts.Ingestion.SmsTemplates;

/// <summary>Published SMS template pack returned to clients (ING-02).</summary>
public sealed record SmsTemplatePackDto(
    Guid Id,
    string PackKey,
    string VersionLabel,
    DateTimeOffset PublishedAtUtc,
    IReadOnlyList<SmsTemplatePatternDto> Patterns);

/// <summary>Single regex template with named groups (samples omitted from API).</summary>
public sealed record SmsTemplatePatternDto(
    Guid Id,
    string BankCode,
    SmsBankMessageKindApi MessageKind,
    string Pattern,
    IReadOnlyList<string> NamedGroups,
    ushort SortOrder);