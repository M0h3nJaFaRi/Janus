using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Projects.Enums;
using Janus.Domain.Models.Core.Aggregate.Projects.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.Projects;

/// <summary>Project, trip, or event with optional budget and reporting currency (PRJ-01).</summary>
public sealed class LedgerProject : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerProject() { }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = null!;

    public LedgerProjectKind Kind { get; private set; }

    /// <summary>Optional reporting currency; transactions may use other currencies.</summary>
    public CurrencyCode? CurrencyCode { get; private set; }

    public decimal? BudgetAmount { get; private set; }

    public DateOnly? StartsOn { get; private set; }

    public DateOnly? EndsOn { get; private set; }

    public string? Notes { get; private set; }

    public bool IsArchived { get; private set; }

    public static LedgerProject Create(
        Guid id,
        Guid ledgerId,
        string name,
        LedgerProjectKind kind,
        CurrencyCode? currencyCode,
        decimal? budgetAmount,
        DateOnly? startsOn,
        DateOnly? endsOn,
        string? notes,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (budgetAmount is < 0m)
            throw new ArgumentOutOfRangeException(nameof(budgetAmount));

        if (startsOn is { } s && endsOn is { } e && e < s)
            throw new InvalidOperationException("Project end date cannot precede start date.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var row = new LedgerProject(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            Kind = kind,
            CurrencyCode = currencyCode,
            BudgetAmount = budgetAmount,
            StartsOn = startsOn,
            EndsOn = endsOn,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            IsArchived = false,
        };

        row.RaiseDomainEvent(new LedgerProjectCreatedEvent(ledgerId, id, at));
        return row;
    }

    public void UpdateDetails(
        string name,
        LedgerProjectKind kind,
        CurrencyCode? currencyCode,
        decimal? budgetAmount,
        DateOnly? startsOn,
        DateOnly? endsOn,
        string? notes,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (budgetAmount is < 0m)
            throw new ArgumentOutOfRangeException(nameof(budgetAmount));

        if (startsOn is { } s && endsOn is { } e && e < s)
            throw new InvalidOperationException("Project end date cannot precede start date.");

        Name = name.Trim();
        Kind = kind;
        CurrencyCode = currencyCode;
        BudgetAmount = budgetAmount;
        StartsOn = startsOn;
        EndsOn = endsOn;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerProjectEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void Archive(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (IsArchived)
            return;

        IsArchived = true;
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerProjectArchivedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private LedgerProject(Guid id, ulong? createdBy) : base(id, createdBy) { }
}