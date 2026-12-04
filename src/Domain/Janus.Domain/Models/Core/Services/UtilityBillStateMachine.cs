using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed utility-bill transitions (OBL-07).</summary>
public static class UtilityBillStateMachine
{
    private static readonly IReadOnlyDictionary<UtilityBillStatus, UtilityBillStatus[]> Allowed =
        new Dictionary<UtilityBillStatus, UtilityBillStatus[]>
        {
            [UtilityBillStatus.Registered] = [UtilityBillStatus.Due, UtilityBillStatus.Cancelled],
            [UtilityBillStatus.Due] = [UtilityBillStatus.Paid, UtilityBillStatus.Overdue, UtilityBillStatus.Cancelled],
            [UtilityBillStatus.Overdue] = [UtilityBillStatus.Paid],
            [UtilityBillStatus.Paid] = [],
            [UtilityBillStatus.Cancelled] = [],
        };

    public static bool CanTransition(UtilityBillStatus from, UtilityBillStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<UtilityBillStatus> AllowedTargets(UtilityBillStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : [];

    public static IEnumerable<(UtilityBillStatus From, UtilityBillStatus To)> AllPairs()
    {
        foreach (UtilityBillStatus from in Enum.GetValues<UtilityBillStatus>())
        foreach (UtilityBillStatus to in Enum.GetValues<UtilityBillStatus>())
            yield return (from, to);
    }
}