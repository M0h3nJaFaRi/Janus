using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Enums;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks;

/// <summary>Ledger-scoped cheque booklet with serial range and per-leaf tracking (OBL-06).</summary>
public sealed class ChequeBook : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<ChequeLeaf> _leaves;
    public const int MaxLeafCount = 500;

    private ChequeBook()
    {
        _leaves = new DomainCollection<ChequeLeaf>();
        Title = null!;
        SerialStart = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>User-visible book label.</summary>
    public string Title { get; private set; }

    /// <summary>Drawer bank for leaves in this book.</summary>
    public string? BankName { get; private set; }

    /// <summary>Serial printed on the first leaf.</summary>
    public string SerialStart { get; private set; }

    /// <summary>Number of leaves generated for this book.</summary>
    public int LeafCount { get; private set; }

    /// <summary>Leaves ordered by sequence.</summary>
    public IReadOnlyList<ChequeLeaf> Leaves => _leaves;

    /// <summary>Creates a book and materializes all leaves.</summary>
    public static ChequeBook Create(
        Guid id,
        Guid ledgerId,
        string title,
        string serialStart,
        int leafCount,
        string? bankName = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (leafCount is < 1 or > MaxLeafCount)
            throw new ArgumentOutOfRangeException(nameof(leafCount));

        var serials = ChequeBookSerialNumbers.BuildRange(serialStart, leafCount);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var book = new ChequeBook(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetTitle(title)
            .SetBankName(bankName)
            .SetSerialStart(serialStart)
            .SetLeafCount(leafCount);

        for (var i = 0; i < leafCount; i++)
        {
            var leaf = ChequeLeaf.Create(
                Guid.CreateVersion7(),
                ledgerId,
                book.Id,
                sequenceNumber: i + 1,
                serials[i],
                createdBy);
            book._leaves.Add(leaf);
        }

        book.RaiseDomainEvent(new ChequeBookCreatedEvent(ledgerId, book.Id, leafCount, at));
        return book;
    }

    /// <summary>Applies editable metadata from <paramref name="input"/>.</summary>
    public void Update(ChequeBook input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetTitle(input.Title);
        SetBankName(input.BankName);

        Touch(modifiedBy);
        RaiseDomainEvent(new ChequeBookEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the book and all leaves.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        foreach (var leaf in _leaves)
            leaf.Delete(deletedBy, at);

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new ChequeBookDeletedEvent(LedgerId, Id, at));
    }

    /// <summary>Reserves the next available leaf or a specific leaf for an issued cheque.</summary>
    public ChequeLeaf ReserveLeafForIssuance(Guid? leafId = null)
    {
        ChequeLeaf? leaf;
        if (leafId.HasValue)
        {
            leaf = _leaves.FirstOrDefault(l => l.Id == leafId.Value);
            if (leaf is null)
                throw new InvalidOperationException("Leaf does not belong to this cheque book.");
        }
        else
        {
            leaf = _leaves
                .Where(l => l.Status == ChequeLeafStatus.Available)
                .OrderBy(l => l.SequenceNumber)
                .FirstOrDefault();
        }

        if (leaf is null || leaf.Status != ChequeLeafStatus.Available)
            throw new InvalidOperationException("No available cheque leaf.");

        return leaf;
    }

    /// <summary>Marks a leaf as used after linking to an issued-cheque obligation.</summary>
    public void LinkLeafToIssuedCheque(Guid leafId, Guid issuedChequeObligationId)
    {
        var leaf = _leaves.FirstOrDefault(l => l.Id == leafId)
            ?? throw new InvalidOperationException("Leaf does not belong to this cheque book.");

        leaf.MarkUsed(issuedChequeObligationId);
        RaiseDomainEvent(new ChequeBookLeafUsedEvent(LedgerId, Id, leafId, issuedChequeObligationId, DomainEventTiming.Resolve(default)));
    }

    /// <summary>Void a leaf that was never issued.</summary>
    public void SpoilLeaf(Guid leafId)
    {
        var leaf = _leaves.FirstOrDefault(l => l.Id == leafId)
            ?? throw new InvalidOperationException("Leaf does not belong to this cheque book.");

        leaf.MarkSpoiled();
    }

    internal ChequeBook SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal ChequeBook SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));
        Title = title.Trim();
        return this;
    }

    internal ChequeBook SetBankName(string? bankName)
    {
        BankName = string.IsNullOrWhiteSpace(bankName) ? null : bankName.Trim();
        return this;
    }

    internal ChequeBook SetSerialStart(string serialStart)
    {
        if (string.IsNullOrWhiteSpace(serialStart))
            throw new ArgumentException("Serial start is required.", nameof(serialStart));
        SerialStart = serialStart.Trim();
        return this;
    }

    internal ChequeBook SetLeafCount(int leafCount)
    {
        if (leafCount is < 1 or > MaxLeafCount)
            throw new ArgumentOutOfRangeException(nameof(leafCount));
        LeafCount = leafCount;
        return this;
    }

    internal bool HasChanges(ChequeBook input) =>
        Title != input.Title
        || BankName != input.BankName;

    private ChequeBook(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _leaves = new DomainCollection<ChequeLeaf>();
        Title = null!;
        SerialStart = null!;
    }
}