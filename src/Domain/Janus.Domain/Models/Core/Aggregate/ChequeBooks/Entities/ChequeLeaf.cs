using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Enums;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities;

/// <summary>One printable leaf in a cheque book.</summary>
public sealed class ChequeLeaf : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    private ChequeLeaf()
    {
        SerialNumber = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent cheque book.</summary>
    public Guid ChequeBookId { get; private set; }

    /// <summary>1-based position within the book.</summary>
    public int SequenceNumber { get; private set; }

    /// <summary>Printed serial on the leaf.</summary>
    public string SerialNumber { get; private set; }

    /// <summary>Availability for issuance.</summary>
    public ChequeLeafStatus Status { get; private set; }

    /// <summary>Issued-cheque obligation when <see cref="Status"/> is <see cref="ChequeLeafStatus.Used"/>.</summary>
    public Guid? IssuedChequeObligationId { get; private set; }

    internal static ChequeLeaf Create(
        Guid id,
        Guid ledgerId,
        Guid chequeBookId,
        int sequenceNumber,
        string serialNumber,
        ulong? createdBy = null) =>
        new ChequeLeaf(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetChequeBookId(chequeBookId)
            .SetSequenceNumber(sequenceNumber)
            .SetSerialNumber(serialNumber)
            .SetStatus(ChequeLeafStatus.Available);

    internal void MarkUsed(Guid issuedChequeObligationId)
    {
        if (Status != ChequeLeafStatus.Available)
            throw new InvalidOperationException($"Leaf {Id} is not available.");

        if (issuedChequeObligationId == Guid.Empty)
            throw new ArgumentException("Obligation id is required.", nameof(issuedChequeObligationId));

        SetStatus(ChequeLeafStatus.Used);
        SetIssuedChequeObligationId(issuedChequeObligationId);
    }

    internal void MarkSpoiled()
    {
        if (Status == ChequeLeafStatus.Used)
            throw new InvalidOperationException("Cannot spoil a leaf already linked to a cheque.");

        SetStatus(ChequeLeafStatus.Spoiled);
        SetIssuedChequeObligationId(null);
    }

    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(
            _domainEvents,
            new ChequeLeafDeletedEvent(LedgerId, ChequeBookId, Id, at));
    }

    internal ChequeLeaf SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal ChequeLeaf SetChequeBookId(Guid chequeBookId)
    {
        ChequeBookId = chequeBookId;
        return this;
    }

    internal ChequeLeaf SetSequenceNumber(int sequenceNumber)
    {
        if (sequenceNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber));
        SequenceNumber = sequenceNumber;
        return this;
    }

    internal ChequeLeaf SetSerialNumber(string serialNumber)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new ArgumentException("Serial number is required.", nameof(serialNumber));
        SerialNumber = serialNumber.Trim();
        return this;
    }

    internal ChequeLeaf SetStatus(ChequeLeafStatus status)
    {
        Status = status;
        return this;
    }

    internal ChequeLeaf SetIssuedChequeObligationId(Guid? issuedChequeObligationId)
    {
        IssuedChequeObligationId = issuedChequeObligationId;
        return this;
    }

    private ChequeLeaf(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        SerialNumber = null!;
    }
}