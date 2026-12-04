using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CashFlow;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal static class ForecastMapping
{
    public static CashFlowForecastDto ToDto(CashFlowForecastResult result) =>
        new(
            result.AsOfOn,
            result.HorizonDays,
            result.FunctionalCurrencyCode,
            result.OpeningLiquidBalance,
            result.LowestBalance,
            result.LowestBalanceOn,
            result.ShortfallWindows.Select(w => new CashFlowShortfallWindowDto(w.StartOn, w.EndOn)).ToArray(),
            result.Buckets.Select(b => new CashFlowForecastBucketDto(
                b.PeriodStart,
                b.PeriodEnd,
                b.IsWeeklyAggregate,
                b.OpeningBalance,
                b.ClosingBalance,
                b.NetMovement)).ToArray(),
            result.Movements.Select(ToMovementDto).ToArray());

    public static CashFlowForecastMovementDto ToMovementDto(CashFlowForecastMovement movement) =>
        new(
            movement.SourceId,
            (CashFlowSourceKindApi)movement.SourceKind,
            movement.Direction is null ? null : (ObligationDirectionApi)movement.Direction,
            (CashFlowCertaintyApi)movement.Certainty,
            movement.DueOn,
            movement.FunctionalImpact,
            movement.Label);

    public static RasGiriResultDto ToDto(RasGiriCalculator.RasGiriResult result, IReadOnlyList<RasGiriCalculator.RasGiriItem> items) =>
        new(
            result.TotalAmount,
            result.WeightedDayOffset,
            result.WeightedAverageDueOn,
            items.Select(i => new RasGiriItemDto(i.ItemId, i.DueOn, i.Amount)).ToArray());
}