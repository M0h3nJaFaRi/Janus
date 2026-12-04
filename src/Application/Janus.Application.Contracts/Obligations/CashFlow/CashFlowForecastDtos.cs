namespace Janus.Application.Contracts.Obligations.CashFlow;

public enum CashFlowCertaintyApi : byte
{
    Certain = 0,
    Probable = 1,
}

public enum CashFlowSourceKindApi : byte
{
    ObligationInstallment = 0,
    ObligationSingleDue = 1,
    RecurringOccurrence = 2,
    BudgetEnvelope = 3,
}

public enum ObligationDirectionApi : byte
{
    Payable = 0,
    Receivable = 1,
}

public sealed record CashFlowForecastMovementDto(
    Guid SourceId,
    CashFlowSourceKindApi SourceKind,
    ObligationDirectionApi? Direction,
    CashFlowCertaintyApi Certainty,
    DateOnly DueOn,
    decimal FunctionalImpact,
    string? Label);

public sealed record CashFlowForecastBucketDto(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    bool IsWeeklyAggregate,
    decimal OpeningBalance,
    decimal ClosingBalance,
    decimal NetMovement);

public sealed record CashFlowShortfallWindowDto(DateOnly StartOn, DateOnly EndOn);

public sealed record CashFlowForecastDto(
    DateOnly AsOfOn,
    int HorizonDays,
    string FunctionalCurrencyCode,
    decimal OpeningLiquidBalance,
    decimal LowestBalance,
    DateOnly? LowestBalanceOn,
    IReadOnlyList<CashFlowShortfallWindowDto> ShortfallWindows,
    IReadOnlyList<CashFlowForecastBucketDto> Buckets,
    IReadOnlyList<CashFlowForecastMovementDto> Movements);

public sealed record RasGiriItemDto(Guid ItemId, DateOnly DueOn, decimal Amount);

public sealed record RasGiriResultDto(
    decimal TotalAmount,
    decimal WeightedDayOffset,
    DateOnly WeightedAverageDueOn,
    IReadOnlyList<RasGiriItemDto> Items);