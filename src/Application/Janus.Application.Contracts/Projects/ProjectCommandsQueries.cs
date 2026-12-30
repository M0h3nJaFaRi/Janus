using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Projects.Enums;

namespace Janus.Application.Contracts.Projects;

public sealed record CreateLedgerProjectCommand(
    Guid LedgerId,
    string Name,
    LedgerProjectKindApi Kind,
    string? CurrencyCode,
    decimal? BudgetAmount,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    string? Notes) : ICommand<LedgerProjectDto>;

public sealed record UpdateLedgerProjectCommand(
    Guid LedgerId,
    Guid ProjectId,
    string Name,
    LedgerProjectKindApi Kind,
    string? CurrencyCode,
    decimal? BudgetAmount,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    string? Notes) : ICommand<LedgerProjectDto>;

public sealed record ArchiveLedgerProjectCommand(Guid LedgerId, Guid ProjectId) : ICommand<LedgerProjectDto>;

public sealed record ListLedgerProjectsQuery(Guid LedgerId, bool IncludeArchived) : IQuery<IReadOnlyList<LedgerProjectDto>>;

public sealed record GetLedgerProjectRollupQuery(Guid LedgerId, Guid ProjectId) : IQuery<LedgerProjectRollupDto>;

public sealed record AssignLedgerTransactionProjectCommand(
    Guid LedgerId,
    Guid LedgerTransactionId,
    Guid? ProjectId) : ICommand<LedgerTransactions.LedgerTransactionDto>;