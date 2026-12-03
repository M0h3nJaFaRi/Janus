using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>
/// Idempotent import row identity: duplicate content hash skips re-posting.
/// </summary>
public sealed class ImportRowFingerprint : Entity<Guid>, ILedgerScoped
{
    private ImportRowFingerprint() { }

    public Guid LedgerId { get; private set; }

    /// <summary>SHA-256 hex (lowercase) of normalized row fields.</summary>
    public string ContentHash { get; private set; } = null!;

    public Guid? LedgerTransactionId { get; private set; }

    public int SourceRowNumber { get; private set; }

    public static ImportRowFingerprint Create(
        Guid id,
        Guid ledgerId,
        string contentHash,
        int sourceRowNumber,
        Guid? ledgerTransactionId = null,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentHash);

        return new ImportRowFingerprint(id, createdBy)
        {
            LedgerId = ledgerId,
            ContentHash = contentHash.Trim().ToLowerInvariant(),
            SourceRowNumber = sourceRowNumber,
            LedgerTransactionId = ledgerTransactionId,
        };
    }

    public void AttachTransaction(Guid ledgerTransactionId, ulong? modifiedBy = null)
    {
        LedgerTransactionId = ledgerTransactionId;
        Touch(modifiedBy);
    }

    private ImportRowFingerprint(Guid id, ulong? createdBy) : base(id, createdBy) { }
}