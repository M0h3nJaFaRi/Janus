using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Planning.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.Planning;

/// <summary>Planned purchase line for wishlist planning (PLN-04).</summary>
public sealed class PlanningWishlistItem : AggregateRoot<Guid>, ILedgerScoped
{
    private PlanningWishlistItem() { }

    public Guid LedgerId { get; private set; }

    public string Title { get; private set; } = null!;

    public Money TargetAmount { get; private set; } = null!;

  /// <summary>Lower numbers surface first in UI.</summary>
    public int PriorityOrder { get; private set; }

    public DateOnly? TargetOn { get; private set; }

    public bool IsPurchased { get; private set; }

    public static PlanningWishlistItem Create(
        Guid id,
        Guid ledgerId,
        string title,
        Money targetAmount,
        int priorityOrder,
        DateOnly? targetOn,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (targetAmount.Amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(targetAmount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var row = new PlanningWishlistItem(id, createdBy)
        {
            LedgerId = ledgerId,
            Title = title.Trim(),
            TargetAmount = targetAmount,
            PriorityOrder = priorityOrder,
            TargetOn = targetOn,
            IsPurchased = false,
        };

        row.RaiseDomainEvent(new PlanningWishlistItemCreatedEvent(ledgerId, id, at));
        return row;
    }

    public void Update(
        string title,
        Money targetAmount,
        int priorityOrder,
        DateOnly? targetOn,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (targetAmount.Amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(targetAmount));

        Title = title.Trim();
        TargetAmount = targetAmount;
        PriorityOrder = priorityOrder;
        TargetOn = targetOn;
        Touch(modifiedBy);
        RaiseDomainEvent(new PlanningWishlistItemEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public void MarkPurchased(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (IsPurchased)
            return;

        IsPurchased = true;
        Touch(modifiedBy);
        RaiseDomainEvent(new PlanningWishlistItemPurchasedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private PlanningWishlistItem(Guid id, ulong? createdBy) : base(id, createdBy) { }
}