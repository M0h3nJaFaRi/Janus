using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>Versioned platform catalog of bank SMS templates (ING-02).</summary>
public sealed class SmsTemplatePack : AggregateRoot<Guid>
{
    private readonly DomainCollection<SmsTemplatePattern> _patterns;

    private SmsTemplatePack()
    {
        _patterns = new DomainCollection<SmsTemplatePattern>();
        PackKey = null!;
        VersionLabel = null!;
    }

    /// <summary>Stable catalog key (e.g. iran-banks).</summary>
    public string PackKey { get; private set; }

    /// <summary>Semantic version label (e.g. 1.0.0).</summary>
    public string VersionLabel { get; private set; }

    /// <summary>UTC instant when this pack version became available to clients.</summary>
    public DateTimeOffset PublishedAtUtc { get; private set; }

    /// <summary>Bank templates contained in this pack.</summary>
    public IReadOnlyList<SmsTemplatePattern> Patterns => _patterns;

    /// <summary>Publishes a new template pack version.</summary>
    public static SmsTemplatePack Create(
        Guid id,
        string packKey,
        string versionLabel,
        DateTimeOffset publishedAtUtc,
        IEnumerable<SmsTemplatePattern> patterns,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(versionLabel);
        ArgumentNullException.ThrowIfNull(patterns);

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var pack = new SmsTemplatePack(id, createdBy)
            .SetPackKey(packKey)
            .SetVersionLabel(versionLabel)
            .SetPublishedAtUtc(publishedAtUtc);

        foreach (var pattern in patterns)
            pack._patterns.Add(pattern);

        pack.RaiseDomainEvent(new SmsTemplatePackCreatedEvent(pack.Id, pack.PackKey, pack.VersionLabel, at));
        return pack;
    }

    /// <summary>Updates publish metadata when a pack is republished.</summary>
    public void Update(SmsTemplatePack input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetPublishedAtUtc(input.PublishedAtUtc);

        Touch(modifiedBy);
        RaiseDomainEvent(new SmsTemplatePackEditedEvent(Id, PackKey, VersionLabel, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the pack.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new SmsTemplatePackDeletedEvent(Id, PackKey, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal SmsTemplatePack SetPackKey(string packKey)
    {
        PackKey = packKey.Trim().ToLowerInvariant();
        return this;
    }

    internal SmsTemplatePack SetVersionLabel(string versionLabel)
    {
        VersionLabel = versionLabel.Trim();
        return this;
    }

    internal SmsTemplatePack SetPublishedAtUtc(DateTimeOffset publishedAtUtc)
    {
        PublishedAtUtc = publishedAtUtc;
        return this;
    }

    internal bool HasChanges(SmsTemplatePack input) => PublishedAtUtc != input.PublishedAtUtc;

    private SmsTemplatePack(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _patterns = new DomainCollection<SmsTemplatePattern>();
        PackKey = null!;
        VersionLabel = null!;
    }
}