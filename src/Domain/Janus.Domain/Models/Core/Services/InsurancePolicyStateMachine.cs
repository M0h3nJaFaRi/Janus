using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed insurance policy transitions (OBL-09).</summary>
public static class InsurancePolicyStateMachine
{
    private static readonly IReadOnlyDictionary<InsurancePolicyStatus, InsurancePolicyStatus[]> Allowed =
        new Dictionary<InsurancePolicyStatus, InsurancePolicyStatus[]>
        {
            [InsurancePolicyStatus.InForce] = [InsurancePolicyStatus.PremiumDue, InsurancePolicyStatus.Expired, InsurancePolicyStatus.Cancelled],
            [InsurancePolicyStatus.PremiumDue] = [InsurancePolicyStatus.Paid, InsurancePolicyStatus.Lapsed, InsurancePolicyStatus.Cancelled],
            [InsurancePolicyStatus.Paid] = [],
            [InsurancePolicyStatus.Lapsed] = [],
            [InsurancePolicyStatus.Expired] = [],
            [InsurancePolicyStatus.Cancelled] = [],
        };

    public static bool CanTransition(InsurancePolicyStatus from, InsurancePolicyStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<InsurancePolicyStatus> AllowedTargets(InsurancePolicyStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : [];

    public static IEnumerable<(InsurancePolicyStatus From, InsurancePolicyStatus To)> AllPairs()
    {
        foreach (InsurancePolicyStatus from in Enum.GetValues<InsurancePolicyStatus>())
        foreach (InsurancePolicyStatus to in Enum.GetValues<InsurancePolicyStatus>())
            yield return (from, to);
    }
}