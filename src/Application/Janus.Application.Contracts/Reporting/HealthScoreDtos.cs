namespace Janus.Application.Contracts.Reporting;

public sealed record FinancialHealthScoreDto(decimal TotalScore, IReadOnlyList<FinancialHealthScoreComponentDto> Components);

public sealed record FinancialHealthScoreComponentDto(string Code, string Label, decimal Weight, decimal RawScore, decimal WeightedScore);

public sealed record LedgerFinancialSummaryDto(
    Guid Id,
    string PeriodKind,
    DateOnly PeriodStartOn,
    DateOnly PeriodEndOn,
    string PayloadJson,
    DateTimeOffset GeneratedAtUtc);