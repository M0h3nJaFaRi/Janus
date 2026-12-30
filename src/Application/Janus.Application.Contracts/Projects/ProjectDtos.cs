using Janus.Application.Contracts.Projects.Enums;

namespace Janus.Application.Contracts.Projects;

public sealed record LedgerProjectDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    LedgerProjectKindApi Kind,
    string? CurrencyCode,
    decimal? BudgetAmount,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    string? Notes,
    bool IsArchived);

public sealed record LedgerProjectRollupDto(
    Guid ProjectId,
    decimal ExpenseTotal,
    decimal? BudgetAmount,
    decimal? BudgetRemaining);