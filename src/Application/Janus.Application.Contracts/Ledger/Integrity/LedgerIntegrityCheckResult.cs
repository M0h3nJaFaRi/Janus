namespace Janus.Application.Contracts.Ledger.Integrity;

/// <summary>
/// Outcome of a ledger integrity verification run.
/// </summary>
/// <param name="PostedEntryCount">Posted entries scanned.</param>
/// <param name="ViolationCount">Entries that failed balance rules.</param>
/// <param name="Violations">Per-entry violation details (no monetary amounts in logs).</param>
public sealed record LedgerIntegrityCheckResult(
    int PostedEntryCount,
    int ViolationCount,
    IReadOnlyList<LedgerIntegrityViolation> Violations);

/// <summary>
/// One posted entry that fails double-entry balance rules.
/// </summary>
public sealed record LedgerIntegrityViolation(
    Guid LedgerId,
    Guid JournalEntryId,
    string ViolationCode,
    string Message);