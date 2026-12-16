using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.SavedSearches.Events;

namespace Janus.Domain.Models.Core.Aggregate.SavedSearches;

/// <summary>Persisted transaction search definition (LED-16).</summary>
public sealed class LedgerSavedSearchFilter : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerSavedSearchFilter() { }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = null!;

    public string QuerySpecJson { get; private set; } = null!;

    public static LedgerSavedSearchFilter Create(
        Guid id,
        Guid ledgerId,
        string name,
        string querySpecJson,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(querySpecJson);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new LedgerSavedSearchFilter(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name.Trim())
            .SetQuerySpecJson(querySpecJson.Trim());

        row.RaiseDomainEvent(new LedgerSavedSearchFilterCreatedEvent(ledgerId, row.Id, at));
        return row;
    }

    public void Update(string name, string querySpecJson, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(querySpecJson);

        SetName(name.Trim());
        SetQuerySpecJson(querySpecJson.Trim());
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerSavedSearchFilterEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerSavedSearchFilterDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal LedgerSavedSearchFilter SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerSavedSearchFilter SetName(string name)
    {
        Name = name;
        return this;
    }

    internal LedgerSavedSearchFilter SetQuerySpecJson(string querySpecJson)
    {
        QuerySpecJson = querySpecJson;
        return this;
    }

    private LedgerSavedSearchFilter(Guid id, ulong? createdBy) : base(id, createdBy) { }
}