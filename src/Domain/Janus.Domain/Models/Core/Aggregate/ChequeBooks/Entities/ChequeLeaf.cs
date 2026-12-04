using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Enums;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities;

/// <summary>One printable leaf in a cheque book.</summary>
public sealed class ChequeLeaf : Entity<Guid>, ILedgerScoped
{
    private ChequeLeaf() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent cheque book.</summary>
    public Guid ChequeBookId { get; private set; }

    /// <summary>1-based position within the book.</summary>
    public int SequenceNumber { get; private set; }

    /// <summary>Printed serial on the leaf.</summary>
    public string SerialNumber { get; private set; } = null!;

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
        ulong? createdBy = null)
    {
        if (sequenceNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber));

        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new ArgumentException("Serial number is required.", nameof(serialNumber));

        return new ChequeLeaf(id, createdBy)
        {
            LedgerId = ledgerId,
            ChequeBookId = chequeBookId,
            SequenceNumber = sequenceNumber,
            SerialNumber = serialNumber.Trim(),
            Status = ChequeLeafStatus.Available,
        };
    }

    internal void MarkUsed(Guid issuedChequeObligationId)
    {
        if (Status != ChequeLeafStatus.Available)
            throw new InvalidOperationException($"Leaf {Id} is not available.");

        if (issuedChequeObligationId == Guid.Empty)
            throw new ArgumentException("Obligation id is required.", nameof(issuedChequeObligationId));

        Status = ChequeLeafStatus.Used;
        IssuedChequeObligationId = issuedChequeObligationId;
    }

    internal void MarkSpoiled()
    {
        if (Status == ChequeLeafStatus.Used)
            throw new InvalidOperationException("Cannot spoil a leaf already linked to a cheque.");

        Status = ChequeLeafStatus.Spoiled;
        IssuedChequeObligationId = null;
    }

    private ChequeLeaf(Guid id, ulong? createdBy) : base(id, createdBy) { }
}