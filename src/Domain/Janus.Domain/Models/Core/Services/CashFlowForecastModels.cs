using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Confidence label for a projected cash movement (ADR 0011).</summary>
public enum CashFlowCertainty : byte
{
    /// <summary>Scheduled obligation with known amount and date.</summary>
    Certain = 0,

    /// <summary>Recurring or optional overlay item.</summary>
    Probable = 1,
}

/// <summary>Origin of a forecast line item.</summary>
public enum CashFlowSourceKind : byte
{
    ObligationInstallment = 0,
    ObligationSingleDue = 1,
    RecurringOccurrence = 2,
    BudgetEnvelope = 3,

    /// <summary>Ephemeral what-if adjustment (PLN-06); never persisted.</summary>
    WhatIfAdjustment = 4,
}

/// <summary>Normalized input row for <see cref="CashFlowForecastEngine"/>.</summary>
public readonly record struct CashFlowForecastMovement(
    Guid SourceId,
    CashFlowSourceKind SourceKind,
    ObligationDirection? Direction,
    CashFlowCertainty Certainty,
    DateOnly DueOn,
    decimal FunctionalImpact,
    string? Label);

/// <summary>One projected balance bucket (daily or weekly).</summary>
public readonly record struct CashFlowForecastBucket(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    bool IsWeeklyAggregate,
    decimal OpeningBalance,
    decimal ClosingBalance,
    decimal NetMovement);

/// <summary>Contiguous civil dates where projected liquid balance stays below zero.</summary>
public readonly record struct CashFlowShortfallWindow(DateOnly StartOn, DateOnly EndOn);

/// <summary>Full forecast projection in ledger functional currency.</summary>
public readonly record struct CashFlowForecastResult(
    DateOnly AsOfOn,
    int HorizonDays,
    string FunctionalCurrencyCode,
    decimal OpeningLiquidBalance,
    decimal LowestBalance,
    DateOnly? LowestBalanceOn,
    IReadOnlyList<CashFlowShortfallWindow> ShortfallWindows,
    IReadOnlyList<CashFlowForecastBucket> Buckets,
    IReadOnlyList<CashFlowForecastMovement> Movements);