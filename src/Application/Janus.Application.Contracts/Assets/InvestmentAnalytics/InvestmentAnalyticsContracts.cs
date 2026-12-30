using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Assets.InvestmentAnalytics;

public sealed record BenchmarkRateInputDto(string Code, string Label, decimal AnnualRatePercent);

public sealed record GetPersonalInvestmentReturnQuery(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    DateOnly? AsOf,
    IReadOnlyList<Guid>? AssetIds,
    IReadOnlyList<BenchmarkRateInputDto> Benchmarks) : IQuery<PersonalInvestmentReturnDto>;

public sealed record PersonalInvestmentReturnDto(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    DateOnly AsOf,
    decimal? PersonalAnnualRatePercent,
    string SolveStatus,
    string? SolverDetail,
    decimal PeriodYears,
    IReadOnlyList<InvestmentBenchmarkDto> Benchmarks,
    IReadOnlyList<InvestmentCashFlowDto> CashFlows);

public sealed record InvestmentBenchmarkDto(
    string Code,
    string Label,
    decimal AnnualRatePercent,
    decimal SpreadVersusPersonalPercent,
    decimal CompoundedReturnPercent);

public sealed record InvestmentCashFlowDto(DateOnly Date, decimal Amount);

public sealed record PortfolioTargetWeightDto(Guid AssetId, decimal TargetPercent);

public sealed record GetPortfolioAllocationAnalysisQuery(
    Guid LedgerId,
    DateOnly? AsOf,
    IReadOnlyList<PortfolioTargetWeightDto> Targets,
    decimal MinimumTradeThreshold = 1m) : IQuery<PortfolioAllocationAnalysisDto>;

public sealed record PortfolioAllocationAnalysisDto(
    Guid LedgerId,
    DateOnly AsOf,
    decimal TotalPortfolioValueFunctional,
    decimal MaxAbsoluteDriftPercent,
    decimal MinimumTradeThreshold,
    IReadOnlyList<PortfolioAllocationDriftLineDto> Lines,
    IReadOnlyList<PortfolioRebalanceTradeDto> SuggestedTrades);

public sealed record PortfolioAllocationDriftLineDto(
    Guid AssetId,
    string Name,
    decimal CurrentPercent,
    decimal TargetPercent,
    decimal DriftPercent,
    decimal CurrentValue,
    decimal TargetValue,
    decimal TradeAmountToTarget);

public sealed record PortfolioRebalanceTradeDto(Guid AssetId, string Name, decimal SignedAmount, string Rationale);

public sealed record GetPortfolioIncomeQuery(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    IReadOnlyList<Guid>? DividendCategoryIds) : IQuery<PortfolioIncomeDto>;

public sealed record PortfolioIncomeDto(
    Guid LedgerId,
    DateOnly From,
    DateOnly To,
    IReadOnlyList<PortfolioDepositInterestLineDto> DepositInterest,
    IReadOnlyList<PortfolioDividendLineDto> Dividends,
    IReadOnlyList<PortfolioIncomeTotalDto> TotalsByCurrency);

public sealed record PortfolioDepositInterestLineDto(
    Guid AssetId,
    string AssetName,
    DateOnly PeriodEndOn,
    decimal Amount,
    string CurrencyCode);

public sealed record PortfolioDividendLineDto(
    Guid? CategoryId,
    string? CategoryName,
    DateOnly ReceivedOn,
    decimal Amount,
    string CurrencyCode);

public sealed record PortfolioIncomeTotalDto(string IncomeType, decimal Amount, string CurrencyCode);

public sealed record SimulateRetirementMonteCarloQuery(
    decimal StartingPortfolio,
    decimal MonthlyContribution,
    decimal AnnualMeanReturnPercent,
    decimal AnnualVolatilityPercent,
    decimal AnnualInflationPercent,
    decimal SafeWithdrawalRatePercent,
    int HorizonMonths,
    int SimulationCount,
    int RandomSeed) : IQuery<RetirementMonteCarloResultDto>, IAllowAnonymous;

public sealed record RetirementMonteCarloResultDto(
    RetirementMonteCarloAssumptionsDto Assumptions,
    int PathsSimulated,
    decimal SuccessRatePercent,
    RetirementPathPercentilesDto EndingBalancePercentiles,
    decimal MedianMonthsToTarget,
    IReadOnlyList<decimal> SampleEndingBalancesFirst10);

public sealed record RetirementMonteCarloAssumptionsDto(
    int SimulationCount,
    int HorizonMonths,
    decimal StartingPortfolio,
    decimal MonthlyContribution,
    decimal AnnualMeanReturnPercent,
    decimal AnnualVolatilityPercent,
    decimal AnnualInflationPercent,
    decimal SafeWithdrawalRatePercent,
    int RandomSeed);

public sealed record RetirementPathPercentilesDto(
    decimal P10EndingBalance,
    decimal P50EndingBalance,
    decimal P90EndingBalance);