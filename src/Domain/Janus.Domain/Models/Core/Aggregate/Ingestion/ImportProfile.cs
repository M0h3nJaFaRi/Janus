using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>
/// Saved column mapping for spreadsheet import (ING-01).
/// </summary>
public sealed class ImportProfile : AggregateRoot<Guid>, ILedgerScoped
{
    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private ImportProfile()
    {
        Name = null!;
        MappingJson = null!;
    }

    private ImportProfile(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
        MappingJson = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Profile display name.</summary>
    public string Name { get; private set; }

    /// <summary>JSON mapping payload (column headers and options).</summary>
    public string MappingJson { get; private set; }

    /// <summary>
    /// Creates an import profile for a ledger.
    /// </summary>
    public static ImportProfile Create(
        Guid id,
        Guid ledgerId,
        string name,
        string mappingJson,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var profile = new ImportProfile(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetMappingJson(mappingJson);

        profile.RaiseDomainEvent(new ImportProfileCreatedEvent(profile.LedgerId, profile.Id, at));
        return profile;
    }

    /// <summary>
    /// Applies editable fields from <paramref name="input"/>.
    /// </summary>
    public void Update(ImportProfile input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetMappingJson(input.MappingJson);

        Touch(modifiedBy);
        RaiseDomainEvent(new ImportProfileEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the import profile.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new ImportProfileDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal ImportProfile SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal ImportProfile SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal ImportProfile SetMappingJson(string mappingJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mappingJson);
        MappingJson = mappingJson;
        return this;
    }

    internal bool HasChanges(ImportProfile input) =>
        Name != input.Name
        || MappingJson != input.MappingJson;
}