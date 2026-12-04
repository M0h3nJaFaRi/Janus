using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed bank-guarantee transitions (OBL-05).</summary>
public static class BankGuaranteeStateMachine
{
    private static readonly IReadOnlyDictionary<BankGuaranteeStatus, BankGuaranteeStatus[]> Allowed =
        new Dictionary<BankGuaranteeStatus, BankGuaranteeStatus[]>
        {
            [BankGuaranteeStatus.Issued] = [BankGuaranteeStatus.Active],
            [BankGuaranteeStatus.Active] = [BankGuaranteeStatus.Expired, BankGuaranteeStatus.Released],
            [BankGuaranteeStatus.Expired] = [],
            [BankGuaranteeStatus.Released] = [],
        };

    public static bool CanTransition(BankGuaranteeStatus from, BankGuaranteeStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<BankGuaranteeStatus> AllowedTargets(BankGuaranteeStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : [];

    public static IEnumerable<(BankGuaranteeStatus From, BankGuaranteeStatus To)> AllPairs()
    {
        foreach (BankGuaranteeStatus from in Enum.GetValues<BankGuaranteeStatus>())
        foreach (BankGuaranteeStatus to in Enum.GetValues<BankGuaranteeStatus>())
            yield return (from, to);
    }
}