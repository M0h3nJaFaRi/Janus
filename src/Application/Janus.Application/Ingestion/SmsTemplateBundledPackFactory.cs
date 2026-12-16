using System.Text.Json;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Application.Ingestion;

/// <summary>Builds the bundled iran-banks template pack v1.0.0 (ING-02).</summary>
public static class SmsTemplateBundledPackFactory
{
    /// <summary>Stable pack key for Iranian retail bank SMS templates.</summary>
    public const string DefaultPackKey = "iran-banks";

    /// <summary>Current bundled semantic version.</summary>
    public const string DefaultVersionLabel = "1.0.0";

    /// <summary>Well-known pack id for idempotent publish in tests.</summary>
    public static readonly Guid DefaultPackId = Guid.Parse("01940000-0000-7000-8000-000000000101");

    /// <summary>Creates the bundled v1 pack with synthetic sample messages.</summary>
    public static SmsTemplatePack CreateV1(DateTimeOffset? publishedAtUtc = null, ulong? createdBy = null)
    {
        var published = publishedAtUtc ?? DateTimeOffset.Parse("2026-12-16T00:00:00Z");

        var mellatPatternId = Guid.Parse("01940000-0000-7000-8000-000000000201");
        var melliPatternId = Guid.Parse("01940000-0000-7000-8000-000000000202");
        var samanPatternId = Guid.Parse("01940000-0000-7000-8000-000000000203");

        var mellat = SmsTemplatePattern.Create(
            mellatPatternId,
            DefaultPackId,
            "mellat",
            SmsBankMessageKind.Withdrawal,
            @"برداشت.*?(?<amount>[\d,]+)\s*ریال",
            """["amount"]""",
            10,
            [
                SmsTemplateSample.Create(
                    Guid.Parse("01940000-0000-7000-8000-000000000301"),
                    mellatPatternId,
                    "بانک ملت: برداشت از کارت 6104***4567 مبلغ 1,250,000 ریال مانده 8,900,000 ریال",
                    """{"amount":"1,250,000"}"""),
            ],
            createdBy);

        var melli = SmsTemplatePattern.Create(
            melliPatternId,
            DefaultPackId,
            "melli",
            SmsBankMessageKind.Deposit,
            @"واریز.*?(?<amount>[\d,]+)\s*ریال",
            """["amount"]""",
            20,
            [
                SmsTemplateSample.Create(
                    Guid.Parse("01940000-0000-7000-8000-000000000302"),
                    melliPatternId,
                    "بانک ملی: واریز به حساب شما مبلغ 3,500,000 ریال",
                    """{"amount":"3,500,000"}"""),
            ],
            createdBy);

        var saman = SmsTemplatePattern.Create(
            samanPatternId,
            DefaultPackId,
            "saman",
            SmsBankMessageKind.Purchase,
            @"خرید.*?(?<amount>[\d,]+)\s*ریال.*?(?<balance>[\d,]+)\s*ریال",
            """["amount","balance"]""",
            30,
            [
                SmsTemplateSample.Create(
                    Guid.Parse("01940000-0000-7000-8000-000000000303"),
                    samanPatternId,
                    "سامان: خرید اینترنتی مبلغ 890,500 ریال موجودی 12,100,200 ریال",
                    """{"amount":"890,500","balance":"12,100,200"}"""),
            ],
            createdBy);

        return SmsTemplatePack.Create(
            DefaultPackId,
            DefaultPackKey,
            DefaultVersionLabel,
            published,
            [mellat, melli, saman],
            createdBy);
    }

    /// <summary>Parses a JSON array of group names stored on patterns.</summary>
    public static IReadOnlyList<string> ParseNamedGroupsJson(string namedGroupsJson) =>
        JsonSerializer.Deserialize<string[]>(namedGroupsJson) ?? Array.Empty<string>();

    /// <summary>Parses expected captures JSON for harness comparisons.</summary>
    public static IReadOnlyDictionary<string, string> ParseExpectedCapturesJson(string expectedCapturesJson) =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(expectedCapturesJson)
        ?? new Dictionary<string, string>(StringComparer.Ordinal);
}