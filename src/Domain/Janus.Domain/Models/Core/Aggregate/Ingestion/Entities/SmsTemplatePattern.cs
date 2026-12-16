using Common.Domain.Collections;
using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;

/// <summary>Regex template for one bank message shape (ING-02).</summary>
public sealed class SmsTemplatePattern : Entity<Guid>
{
    private readonly DomainCollection<SmsTemplateSample> _samples;

    private SmsTemplatePattern()
    {
        _samples = new DomainCollection<SmsTemplateSample>();
        BankCode = null!;
        Pattern = null!;
        NamedGroupsJson = null!;
    }

    /// <summary>Owning pack identifier.</summary>
    public Guid PackId { get; private set; }

    /// <summary>Short bank identifier (e.g. mellat, melli).</summary>
    public string BankCode { get; private set; }

    /// <summary>Human classification of the SMS.</summary>
    public SmsBankMessageKind MessageKind { get; private set; }

    /// <summary>.NET regex pattern (named groups).</summary>
    public string Pattern { get; private set; }

    /// <summary>JSON array of required named group names in display order.</summary>
    public string NamedGroupsJson { get; private set; }

    /// <summary>Relative priority when multiple patterns could match.</summary>
    public ushort SortOrder { get; private set; }

    /// <summary>Harness fixtures for this pattern.</summary>
    public IReadOnlyList<SmsTemplateSample> Samples => _samples;

    /// <summary>Creates a pattern with optional samples.</summary>
    public static SmsTemplatePattern Create(
        Guid id,
        Guid packId,
        string bankCode,
        SmsBankMessageKind messageKind,
        string pattern,
        string namedGroupsJson,
        ushort sortOrder,
        IEnumerable<SmsTemplateSample>? samples = null,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bankCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(pattern);
        ArgumentException.ThrowIfNullOrWhiteSpace(namedGroupsJson);

        var entity = new SmsTemplatePattern(id, createdBy)
        {
            PackId = packId,
            BankCode = bankCode.Trim().ToLowerInvariant(),
            MessageKind = messageKind,
            Pattern = pattern.Trim(),
            NamedGroupsJson = namedGroupsJson.Trim(),
            SortOrder = sortOrder,
        };

        if (samples is not null)
        {
            foreach (var sample in samples)
                entity._samples.Add(sample);
        }

        return entity;
    }

    private SmsTemplatePattern(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _samples = new DomainCollection<SmsTemplateSample>();
        BankCode = null!;
        Pattern = null!;
        NamedGroupsJson = null!;
    }
}