using Common.Application.Cqrs.Abstractions;
using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Ledger.BulkEdit;
using Janus.Application.Contracts.LedgerTransactions;
using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.Contracts.Ledger.Search;

public sealed record LedgerTransactionSearchSpecDto(
    DateOnly? OccurredOnFrom,
    DateOnly? OccurredOnTo,
    decimal? AmountMin,
    decimal? AmountMax,
    IReadOnlyList<LedgerTransactionKindApi>? Kinds,
    IReadOnlyList<ulong>? PrimaryAccountIds,
    Guid? CategoryId,
    Guid? TagId,
    string? MemoContains);

public sealed record SearchLedgerTransactionsQuery(
    Guid LedgerId,
    LedgerTransactionSearchSpecDto Spec,
    int Skip = 0,
    int Take = 100) : IQuery<IReadOnlyList<LedgerTransactionDto>>;

public sealed record LedgerSavedSearchFilterDto(Guid Id, Guid LedgerId, string Name, LedgerTransactionSearchSpecDto Spec);

public sealed record CreateLedgerSavedSearchFilterCommand(
    Guid LedgerId,
    string Name,
    LedgerTransactionSearchSpecDto Spec,
    Guid IdempotencyId) : ICommand<LedgerSavedSearchFilterDto>;

public sealed record UpdateLedgerSavedSearchFilterCommand(
    Guid LedgerId,
    Guid FilterId,
    string Name,
    LedgerTransactionSearchSpecDto Spec,
    Guid IdempotencyId) : ICommand<LedgerSavedSearchFilterDto>;

public sealed record DeleteLedgerSavedSearchFilterCommand(
    Guid LedgerId,
    Guid FilterId,
    Guid IdempotencyId) : ICommand<Unit>;

public sealed record ListLedgerSavedSearchFiltersQuery(Guid LedgerId)
    : IQuery<IReadOnlyList<LedgerSavedSearchFilterDto>>;

public sealed record ApplyBulkEditBySearchCommand(
    Guid LedgerId,
    LedgerTransactionSearchSpecDto SearchSpec,
    BulkEditPatchDto Patch,
    int MaxTransactions,
    Guid IdempotencyId) : ICommand<LedgerBulkEditSessionDto>;