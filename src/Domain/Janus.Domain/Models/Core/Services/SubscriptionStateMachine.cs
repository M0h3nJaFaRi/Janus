using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed subscription billing transitions (OBL-08).</summary>
public static class SubscriptionStateMachine
{
    private static readonly IReadOnlyDictionary<SubscriptionStatus, SubscriptionStatus[]> Allowed =
        new Dictionary<SubscriptionStatus, SubscriptionStatus[]>
        {
            [SubscriptionStatus.Active] = [SubscriptionStatus.BillingDue, SubscriptionStatus.Cancelled],
            [SubscriptionStatus.BillingDue] = [SubscriptionStatus.Paid, SubscriptionStatus.Overdue, SubscriptionStatus.Cancelled],
            [SubscriptionStatus.Overdue] = [SubscriptionStatus.Paid],
            [SubscriptionStatus.Paid] = [],
            [SubscriptionStatus.Cancelled] = [],
        };

    public static bool CanTransition(SubscriptionStatus from, SubscriptionStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<SubscriptionStatus> AllowedTargets(SubscriptionStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : [];

    public static IEnumerable<(SubscriptionStatus From, SubscriptionStatus To)> AllPairs()
    {
        foreach (SubscriptionStatus from in Enum.GetValues<SubscriptionStatus>())
        foreach (SubscriptionStatus to in Enum.GetValues<SubscriptionStatus>())
            yield return (from, to);
    }
}