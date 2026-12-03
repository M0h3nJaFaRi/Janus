namespace Janus.Application.Contracts.Ledgers.Integrity;

/// <summary>
/// One posted entry that fails double-entry balance rules.
/// </summary>
public sealed record LedgerIntegrityViolation(
    Guid LedgerId,
    Guid JournalEntryId,
    string ViolationCode,
    string Message);