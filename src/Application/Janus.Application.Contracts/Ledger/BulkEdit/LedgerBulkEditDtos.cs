using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.LedgerTransactions.Classification;

namespace Janus.Application.Contracts.Ledger.BulkEdit;

public sealed record BulkEditPatchDto(
    bool ChangeMemo,
    string? Memo,
    bool ChangeClassification,
    IReadOnlyList<LedgerTransactionCategorySplitDto>? Splits,
    IReadOnlyList<Guid>? TagIds);

public sealed record LedgerBulkEditSessionDto(
    Guid Id,
    Guid LedgerId,
    string Status,
    int AffectedCount,
    DateTimeOffset CreatedAt);

public sealed record ApplyBulkEditByIdsCommand(
    Guid LedgerId,
    IReadOnlyList<Guid> TransactionIds,
    BulkEditPatchDto Patch,
    Guid IdempotencyId) : ICommand<LedgerBulkEditSessionDto>;

public sealed record UndoLedgerBulkEditCommand(
    Guid LedgerId,
    Guid SessionId,
    Guid IdempotencyId) : ICommand<LedgerBulkEditSessionDto>;

public sealed record GetLedgerBulkEditSessionQuery(Guid LedgerId, Guid SessionId)
    : IQuery<LedgerBulkEditSessionDto>;