using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Services.Planning;

/// <summary>PLN-06 runs forecast math in-memory without persistence.</summary>
public static class WhatIfScenarioRunner
{
    public sealed record Adjustment(Guid SourceId, decimal DeltaFunctionalAmount, DateOnly EffectiveOn);

    public static CashFlowForecastResult Run(
        DateOnly asOfOn,
        int horizonDays,
        string functionalCurrencyCode,
        decimal openingLiquidBalance,
        IReadOnlyList<CashFlowForecastMovement> baseMovements,
        IReadOnlyList<Adjustment> adjustments)
    {
        var merged = baseMovements.ToList();
        foreach (var adj in adjustments)
        {
            merged.Add(new CashFlowForecastMovement(
                adj.SourceId,
                CashFlowSourceKind.WhatIfAdjustment,
                adj.DeltaFunctionalAmount >= 0m ? ObligationDirection.Receivable : ObligationDirection.Payable,
                CashFlowCertainty.Probable,
                adj.EffectiveOn,
                adj.DeltaFunctionalAmount,
                "What-if adjustment"));
        }

        return CashFlowForecastEngine.Build(asOfOn, horizonDays, functionalCurrencyCode, openingLiquidBalance, merged);
    }
}