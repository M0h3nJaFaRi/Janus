namespace Janus.Application.Contracts.Ledgers;

/// <summary>
/// Ledger workspace summary returned by list/get APIs.
/// </summary>
public sealed record LedgerDto(
    Guid Id,
    string Name,
    string BaseCurrencyCode,
    LedgerEncryptionModeApi EncryptionMode);