using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Reporting;

public sealed record GetFinancialHealthScoreQuery(Guid LedgerId) : IQuery<FinancialHealthScoreDto>;

public sealed record ListLedgerFinancialSummariesQuery(Guid LedgerId, string? PeriodKind, int Take = 12)
    : IQuery<IReadOnlyList<LedgerFinancialSummaryDto>>;

public sealed record GenerateDueFinancialSummariesCommand(DateOnly AsOfDate, Guid IdempotencyId)
    : IIdempotentCommand<GenerateDueFinancialSummariesResultDto>, IAllowAnonymous;

public sealed record GenerateDueFinancialSummariesResultDto(int LedgersScanned, int SummariesCreated, int Skipped);