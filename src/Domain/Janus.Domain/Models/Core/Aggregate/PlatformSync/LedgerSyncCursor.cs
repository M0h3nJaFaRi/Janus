using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.PlatformSync;

/// <summary>Per-ledger monotonic <c>change_log.seq</c> allocator (PLT-06, ADR 0005).</summary>
public sealed class LedgerSyncCursor : ILedgerScoped
{
    private LedgerSyncCursor() { }

    public Guid LedgerId { get; private set; }

  /// <summary>Next sequence number to assign (1-based).</summary>
    public ulong NextSeq { get; private set; }

    public static LedgerSyncCursor Create(Guid ledgerId) =>
        new() { LedgerId = ledgerId, NextSeq = 1 };

    /// <summary>Reserves and returns the next sequence value.</summary>
    public ulong TakeNext()
    {
        var assigned = NextSeq;
        NextSeq++;
        return assigned;
    }

    public ulong LatestAssignedSeq => NextSeq > 0 ? NextSeq - 1 : 0;
}