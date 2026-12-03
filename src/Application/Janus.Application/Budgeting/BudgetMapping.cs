using Janus.Application.Contracts.Budgeting;
using Janus.Domain.Models.Core.Aggregate.BudgetEnvelopes;
using Janus.Domain.Models.Core.Aggregate.BudgetLedgerSettings;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;

namespace Janus.Application.Budgeting;

internal static class BudgetMapping
{
    public static BudgetLedgerSettingsDto ToDto(this BudgetLedgerSettings settings) =>
        new(settings.LedgerId, settings.CalendarKind.ToApi());

    public static BudgetPeriodSummaryDto ToSummaryDto(this BudgetPeriod period) =>
        new(
            period.Id,
            period.LedgerId,
            period.CalendarKind.ToApi(),
            period.JalaliYear,
            period.JalaliMonth,
            period.StartOn,
            period.EndOn);

    public static BudgetPeriodDto ToDetailDto(
        this BudgetPeriod period,
        IReadOnlyList<BudgetCategoryAllocation> allocations) =>
        new(
            period.Id,
            period.LedgerId,
            period.CalendarKind.ToApi(),
            period.JalaliYear,
            period.JalaliMonth,
            period.StartOn,
            period.EndOn,
            allocations.Select(a => a.ToDto()).ToArray());

    public static BudgetCategoryAllocationDto ToDto(this BudgetCategoryAllocation allocation) =>
        new(
            allocation.Id,
            allocation.CategoryId,
            allocation.PlannedAmount,
            allocation.CurrencyCode,
            allocation.RolloverPolicy.ToApi(),
            allocation.RolloverCarryIn);

    public static BudgetPeriodCalendarKindApi ToApi(this BudgetPeriodCalendarKind kind) =>
        kind switch
        {
            BudgetPeriodCalendarKind.Jalali => BudgetPeriodCalendarKindApi.Jalali,
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };

    public static BudgetPeriodCalendarKind ToDomain(this BudgetPeriodCalendarKindApi kind) =>
        kind switch
        {
            BudgetPeriodCalendarKindApi.Jalali => BudgetPeriodCalendarKind.Jalali,
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };

    public static BudgetRolloverPolicyApi ToApi(this BudgetRolloverPolicy policy) =>
        (BudgetRolloverPolicyApi)policy;

    public static BudgetRolloverPolicy ToDomain(this BudgetRolloverPolicyApi policy) =>
        (BudgetRolloverPolicy)policy;

    public static BudgetEnvelopeDto ToDto(this BudgetEnvelope envelope) =>
        new(envelope.Id, envelope.LedgerId, envelope.Name, envelope.CategoryId, envelope.SortOrder);

    public static BudgetEnvelopeFundingDto ToDto(this BudgetEnvelopeFunding funding) =>
        new(funding.Id, funding.BudgetEnvelopeId, funding.BudgetPeriodId, funding.AssignedAmount, funding.CurrencyCode);
}