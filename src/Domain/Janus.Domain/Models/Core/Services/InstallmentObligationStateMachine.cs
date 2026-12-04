using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed installment status transitions (ADR 0010).</summary>
public static class InstallmentObligationStateMachine
{
    private static readonly IReadOnlyDictionary<InstallmentStatus, InstallmentStatus[]> Allowed =
        new Dictionary<InstallmentStatus, InstallmentStatus[]>
        {
            [InstallmentStatus.Scheduled] = [InstallmentStatus.Due, InstallmentStatus.Prepaid],
            [InstallmentStatus.Due] = [InstallmentStatus.Paid, InstallmentStatus.Overdue, InstallmentStatus.Prepaid],
            [InstallmentStatus.Overdue] = [InstallmentStatus.Paid],
            [InstallmentStatus.Paid] = [],
            [InstallmentStatus.Prepaid] = [],
        };

    /// <summary>Whether <paramref name="to"/> is legal from <paramref name="from"/>.</summary>
    public static bool CanTransition(InstallmentStatus from, InstallmentStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);

    /// <summary>All targets legal from <paramref name="from"/>.</summary>
    public static IReadOnlyList<InstallmentStatus> AllowedTargets(InstallmentStatus from) =>
        Allowed.TryGetValue(from, out var next) ? next : [];

    /// <summary>Every ordered pair for test matrices.</summary>
    public static IEnumerable<(InstallmentStatus From, InstallmentStatus To)> AllPairs()
    {
        foreach (InstallmentStatus from in Enum.GetValues<InstallmentStatus>())
        foreach (InstallmentStatus to in Enum.GetValues<InstallmentStatus>())
            yield return (from, to);
    }
}