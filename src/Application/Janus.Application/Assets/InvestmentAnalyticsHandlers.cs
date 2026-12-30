using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Framework.Time;
using Janus.Application.Assets.Ports;
using Janus.Application.Contracts.Assets.InvestmentAnalytics;
using Janus.Application.Ledgers;
using Janus.Application.Obligations;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.Services.Assets;
using static Janus.Application.Assets.Ports.IInvestmentAnalyticsReadModel;

namespace Janus.Application.Assets;

internal sealed class GetPersonalInvestmentReturnAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetPersonalInvestmentReturnQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetPersonalInvestmentReturnQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetPersonalInvestmentReturnQueryHandler(IAssetRepository assets)
    : IQueryHandler<GetPersonalInvestmentReturnQuery, PersonalInvestmentReturnDto>
{
    public async Task<PersonalInvestmentReturnDto> HandleAsync(GetPersonalInvestmentReturnQuery request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf ?? request.To;
        var assetList = await assets.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (request.AssetIds is { Count: > 0 })
        {
            var filter = request.AssetIds.ToHashSet();
            assetList = assetList.Where(a => filter.Contains(a.Id)).ToList();
        }

        var flows = InvestmentPortfolioCashFlowBuilder.BuildForAssets(assetList, asOf);
        var solve = XirrCalculator.Solve(flows.Select(f => new XirrCalculator.CashFlow(f.Date, f.Amount)).ToList());
        var periodYears = InvestmentBenchmarkComparator.ComputePeriodYears(request.From, asOf);

        InvestmentBenchmarkComparator.ComparisonResult? comparison = null;
        if (solve.AnnualRate is { } rate && request.Benchmarks is { Count: > 0 })
        {
            var benchmarkInputs = request.Benchmarks
                .Select(b => new InvestmentBenchmarkComparator.BenchmarkInput(b.Code, b.Label, b.AnnualRatePercent))
                .ToList();
            comparison = InvestmentBenchmarkComparator.Compare(rate, periodYears, benchmarkInputs);
        }

        return new PersonalInvestmentReturnDto(
            request.LedgerId,
            request.From,
            request.To,
            asOf,
            solve.AnnualRate is { } annual ? Math.Round(annual * 100m, 6, MidpointRounding.ToEven) : null,
            solve.Status.ToString(),
            solve.Detail,
            periodYears,
            comparison?.Benchmarks.Select(b => new InvestmentBenchmarkDto(
                b.Code,
                b.Label,
                b.AnnualRatePercent,
                b.SpreadVersusPersonalPercent,
                b.CompoundedReturnPercent)).ToArray() ?? [],
            flows.Select(f => new InvestmentCashFlowDto(f.Date, f.Amount)).ToArray());
    }
}

internal sealed class GetPortfolioAllocationAnalysisAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetPortfolioAllocationAnalysisQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetPortfolioAllocationAnalysisQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetPortfolioAllocationAnalysisQueryHandler(
    IAssetRepository assets,
    ILedgerRepository ledgers,
    IExchangeRateRepository exchangeRates,
    ISystemClock clock) : IQueryHandler<GetPortfolioAllocationAnalysisQuery, PortfolioAllocationAnalysisDto>
{
    public async Task<PortfolioAllocationAnalysisDto> HandleAsync(GetPortfolioAllocationAnalysisQuery request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf ?? DateOnly.FromDateTime(clock.UtcNow.UtcDateTime);
        var ledger = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new Common.Domain.Exceptions.Adapters.NotFoundException("Ledger", request.LedgerId);

        var assetList = await assets.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var plLines = AssetProfitLossReportComposer.Compose(assetList, asOf);
        var rates = await exchangeRates.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        var fx = new ForecastFunctionalConverter(
            ledger.BaseCurrencyCode,
            request.LedgerId,
            clock.UtcNow,
            rates);

        var functionalByAsset = new Dictionary<Guid, decimal>();
        foreach (var line in plLines)
        {
            if (line.MarketValue is not { } market || market <= 0m)
                continue;

            functionalByAsset[line.AssetId] = fx.ToFunctional(market, line.CurrencyCode);
        }

        var holdings = plLines
            .Where(l => functionalByAsset.ContainsKey(l.AssetId))
            .Select(l => new PortfolioAllocationRebalancer.Holding(l.AssetId, l.Name, functionalByAsset[l.AssetId]))
            .ToList();

        var targets = request.Targets
            .Select(t => new PortfolioAllocationRebalancer.TargetWeight(t.AssetId, t.TargetPercent))
            .ToList();

        var analysis = PortfolioAllocationRebalancer.Analyze(holdings, targets, request.MinimumTradeThreshold);

        return new PortfolioAllocationAnalysisDto(
            request.LedgerId,
            asOf,
            analysis.TotalPortfolioValue,
            analysis.MaxAbsoluteDriftPercent,
            analysis.MinimumTradeThreshold,
            analysis.Lines.Select(l => new PortfolioAllocationDriftLineDto(
                l.AssetId,
                l.Name,
                l.CurrentPercent,
                l.TargetPercent,
                l.DriftPercent,
                l.CurrentValue,
                l.TargetValue,
                l.TradeAmountToTarget)).ToArray(),
            analysis.SuggestedTrades.Select(t => new PortfolioRebalanceTradeDto(
                t.AssetId,
                t.Name,
                t.SignedAmount,
                t.Rationale)).ToArray());
    }
}

internal sealed class GetPortfolioIncomeAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetPortfolioIncomeQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetPortfolioIncomeQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetPortfolioIncomeQueryHandler(IInvestmentAnalyticsReadModel readModel)
    : IQueryHandler<GetPortfolioIncomeQuery, PortfolioIncomeDto>
{
    public async Task<PortfolioIncomeDto> HandleAsync(GetPortfolioIncomeQuery request, CancellationToken cancellationToken)
    {
        var depositRows = await readModel
            .ListPostedDepositInterestAsync(request.LedgerId, request.From, request.To, cancellationToken)
            .ConfigureAwait(false);
        var dividendRows = await readModel
            .ListDividendIncomeAsync(request.LedgerId, request.From, request.To, request.DividendCategoryIds, cancellationToken)
            .ConfigureAwait(false);

        var summary = PortfolioIncomeSummarizer.Summarize(
            request.From,
            request.To,
            depositRows.Select(r => new PortfolioIncomeSummarizer.DepositInterestLine(
                r.AssetId, r.AssetName, r.PeriodEndOn, r.Amount, r.CurrencyCode)).ToList(),
            dividendRows.Select(r => new PortfolioIncomeSummarizer.DividendLine(
                r.CategoryId, r.CategoryName, r.ReceivedOn, r.Amount, r.CurrencyCode)).ToList());

        return new PortfolioIncomeDto(
            request.LedgerId,
            summary.From,
            summary.To,
            summary.DepositInterest.Select(l => new PortfolioDepositInterestLineDto(
                l.AssetId, l.AssetName, l.PeriodEndOn, l.Amount, l.CurrencyCode)).ToArray(),
            summary.Dividends.Select(l => new PortfolioDividendLineDto(
                l.CategoryId, l.CategoryName, l.ReceivedOn, l.Amount, l.CurrencyCode)).ToArray(),
            summary.TotalsByCurrency.Select(t => new PortfolioIncomeTotalDto(t.IncomeType, t.Amount, t.CurrencyCode)).ToArray());
    }
}

internal sealed class SimulateRetirementMonteCarloQueryHandler
    : IQueryHandler<SimulateRetirementMonteCarloQuery, RetirementMonteCarloResultDto>
{
    public Task<RetirementMonteCarloResultDto> HandleAsync(SimulateRetirementMonteCarloQuery request, CancellationToken cancellationToken)
    {
        var assumptions = new RetirementMonteCarloSimulator.Assumptions(
            request.SimulationCount,
            request.HorizonMonths,
            request.StartingPortfolio,
            request.MonthlyContribution,
            request.AnnualMeanReturnPercent,
            request.AnnualVolatilityPercent,
            request.AnnualInflationPercent,
            request.SafeWithdrawalRatePercent,
            request.RandomSeed);

        var result = RetirementMonteCarloSimulator.Simulate(assumptions);
        return Task.FromResult(Map(result));
    }

    private static RetirementMonteCarloResultDto Map(RetirementMonteCarloSimulator.Result result) =>
        new(
            new RetirementMonteCarloAssumptionsDto(
                result.Assumptions.SimulationCount,
                result.Assumptions.HorizonMonths,
                result.Assumptions.StartingPortfolio,
                result.Assumptions.MonthlyContribution,
                result.Assumptions.AnnualMeanReturnPercent,
                result.Assumptions.AnnualVolatilityPercent,
                result.Assumptions.AnnualInflationPercent,
                result.Assumptions.SafeWithdrawalRatePercent,
                result.Assumptions.RandomSeed),
            result.PathsSimulated,
            result.SuccessRatePercent,
            new RetirementPathPercentilesDto(
                result.EndingBalancePercentiles.P10EndingBalance,
                result.EndingBalancePercentiles.P50EndingBalance,
                result.EndingBalancePercentiles.P90EndingBalance),
            result.MedianMonthsToTarget,
            result.SampleEndingBalancesFirst10);
}