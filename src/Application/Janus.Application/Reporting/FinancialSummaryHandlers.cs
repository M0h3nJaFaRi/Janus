using System.Text.Json;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Framework.Time;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Contracts.Reporting;
using Janus.Application.Planning.Ports;
using Janus.Domain.Models.Core.Aggregate.Reporting;
using Janus.Domain.Models.Core.Aggregate.Reporting.Enums;
using Janus.Domain.Models.Core.Aggregate.Reporting.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Reporting;

internal sealed class GetFinancialHealthScoreQueryHandler(IPlanningInsightsReadModel insights, ISystemClock clock)
    : IQueryHandler<GetFinancialHealthScoreQuery, FinancialHealthScoreDto>
{
    public async Task<FinancialHealthScoreDto> HandleAsync(GetFinancialHealthScoreQuery request, CancellationToken cancellationToken)
    {
        var to = DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var from = to.AddMonths(-1);
        var (income, expense) = await insights.GetPeriodTotalsAsync(request.LedgerId, from, to, cancellationToken).ConfigureAwait(false);

        var savingsRate = income <= 0m ? 0m : Math.Max(0m, (income - expense) / income * 100m);
        var adherence = income <= 0m ? 100m : Math.Max(0m, 100m - Math.Min(100m, expense / income * 100m));

        var result = FinancialHealthScoreCalculator.Compute(
            new FinancialHealthScoreCalculator.Input(3m, adherence, 25m, savingsRate));

        return new FinancialHealthScoreDto(
            result.TotalScore,
            result.Components.Select(c => new FinancialHealthScoreComponentDto(c.Code, c.Label, c.Weight, c.RawScore, c.WeightedScore)).ToList());
    }
}

internal sealed class ListLedgerFinancialSummariesQueryHandler(ILedgerFinancialSummaryRepository summaries)
    : IQueryHandler<ListLedgerFinancialSummariesQuery, IReadOnlyList<LedgerFinancialSummaryDto>>
{
    public async Task<IReadOnlyList<LedgerFinancialSummaryDto>> HandleAsync(
        ListLedgerFinancialSummariesQuery request,
        CancellationToken cancellationToken)
    {
        FinancialSummaryPeriodKind? kind = request.PeriodKind?.ToLowerInvariant() switch
        {
            "week" => FinancialSummaryPeriodKind.Week,
            "month" => FinancialSummaryPeriodKind.Month,
            _ => null,
        };

        var rows = await summaries.ListRecentAsync(request.LedgerId, kind, request.Take, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => new LedgerFinancialSummaryDto(
            r.Id,
            r.PeriodKind.ToString(),
            r.PeriodStartOn,
            r.PeriodEndOn,
            r.PayloadJson,
            r.GeneratedAtUtc)).ToList();
    }
}

internal sealed class GenerateDueFinancialSummariesCommandHandler(
    ILedgerFinancialSummaryRepository summaries,
    IPlanningInsightsReadModel insights,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<GenerateDueFinancialSummariesCommand, GenerateDueFinancialSummariesResultDto>
{
    public async Task<GenerateDueFinancialSummariesResultDto> HandleAsync(
        GenerateDueFinancialSummariesCommand request,
        CancellationToken cancellationToken)
    {
        var asOf = request.AsOfDate;
        var ledgerIds = await summaries.ListLedgerIdsAsync(cancellationToken).ConfigureAwait(false);
        var created = 0;
        var skipped = 0;

        var (monthStart, monthEnd) = (new DateOnly(asOf.Year, asOf.Month, 1), asOf);

        foreach (var ledgerId in ledgerIds)
        {
            var (income, expense) = await insights.GetPeriodTotalsAsync(ledgerId, monthStart, monthEnd, cancellationToken).ConfigureAwait(false);
            var payload = JsonSerializer.Serialize(new { income, expense, period = "month" });
            var summary = LedgerFinancialSummary.Create(
                Guid.CreateVersion7(),
                ledgerId,
                FinancialSummaryPeriodKind.Month,
                monthStart,
                monthEnd,
                payload,
                clock.UtcNow);

            if (await summaries.TryAddAsync(summary, cancellationToken).ConfigureAwait(false))
                created++;
            else
                skipped++;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GenerateDueFinancialSummariesResultDto(ledgerIds.Count, created, skipped);
    }
}