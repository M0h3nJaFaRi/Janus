using Janus.Application.Contracts.Accounts;
using Janus.Application.Contracts.Categories;
using Janus.Application.Contracts.LedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.Classification;
using Janus.Application.Contracts.Ledgers;
using Janus.Application.Contracts.Tags;

namespace Janus.Application.Contracts.Reporting.Export;

/// <summary>Portable ledger snapshot for backup and round-trip validation (PLT-04).</summary>
public sealed record LedgerFullExportPayloadDto(
    int FormatVersion,
    DateTimeOffset ExportedAtUtc,
    LedgerDto Ledger,
    IReadOnlyList<AccountDto> Accounts,
    IReadOnlyList<TransactionCategoryDto> Categories,
    IReadOnlyList<TransactionTagDto> Tags,
    IReadOnlyList<LedgerTransactionDto> Transactions,
    IReadOnlyList<LedgerTransactionExportClassificationDto> Classifications);

public sealed record LedgerTransactionExportClassificationDto(
    Guid TransactionId,
    LedgerTransactionClassificationDto Classification);