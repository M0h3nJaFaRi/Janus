using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Events;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>Ledger-scoped automation rule (ING-03).</summary>
public sealed class IngestionRule : AggregateRoot<Guid>, ILedgerScoped
{
    private IngestionRule()
    {
        Name = null!;
        DefinitionJson = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Display name.</summary>
    public string Name { get; private set; }

    /// <summary>Whether the rule participates in evaluation.</summary>
    public bool IsEnabled { get; private set; }

    /// <summary>Ordering key within the ledger.</summary>
    public ushort SortOrder { get; private set; }

    /// <summary>Stops later rules when this rule matches.</summary>
    public bool StopProcessing { get; private set; }

    /// <summary>ADR 0014 JSON contract.</summary>
    public string DefinitionJson { get; private set; }

    /// <summary>Creates a rule after validating <paramref name="definitionJson"/>.</summary>
    public static IngestionRule Create(
        Guid id,
        Guid ledgerId,
        string name,
        bool isEnabled,
        ushort sortOrder,
        bool stopProcessing,
        string definitionJson,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        _ = IngestionRuleDefinitionParser.Parse(definitionJson);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var rule = new IngestionRule(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetIsEnabled(isEnabled)
            .SetSortOrder(sortOrder)
            .SetStopProcessing(stopProcessing)
            .SetDefinitionJson(definitionJson);

        rule.RaiseDomainEvent(new IngestionRuleCreatedEvent(ledgerId, rule.Id, at));
        return rule;
    }

    /// <summary>Updates editable fields.</summary>
    public void Update(IngestionRule input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetIsEnabled(input.IsEnabled);
        SetSortOrder(input.SortOrder);
        SetStopProcessing(input.StopProcessing);
        SetDefinitionJson(input.DefinitionJson);

        Touch(modifiedBy);
        RaiseDomainEvent(new IngestionRuleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the rule.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new IngestionRuleDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Parses the persisted definition.</summary>
    public IngestionRuleDefinition GetDefinition() => IngestionRuleDefinitionParser.Parse(DefinitionJson);

    internal IngestionRule SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal IngestionRule SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal IngestionRule SetIsEnabled(bool isEnabled)
    {
        IsEnabled = isEnabled;
        return this;
    }

    internal IngestionRule SetSortOrder(ushort sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }

    internal IngestionRule SetStopProcessing(bool stopProcessing)
    {
        StopProcessing = stopProcessing;
        return this;
    }

    internal IngestionRule SetDefinitionJson(string definitionJson)
    {
        _ = IngestionRuleDefinitionParser.Parse(definitionJson);
        DefinitionJson = definitionJson.Trim();
        return this;
    }

    internal bool HasChanges(IngestionRule input) =>
        Name != input.Name
        || IsEnabled != input.IsEnabled
        || SortOrder != input.SortOrder
        || StopProcessing != input.StopProcessing
        || DefinitionJson != input.DefinitionJson;

    private IngestionRule(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
        DefinitionJson = null!;
    }
}