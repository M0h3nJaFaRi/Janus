using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed issued-cheque status transitions (M3 prompt / OBL-02).</summary>
public static class IssuedChequeStateMachine
{
    private static readonly IReadOnlyDictionary<IssuedChequeStatus, IssuedChequeStatus[]> Allowed =
        new Dictionary<IssuedChequeStatus, IssuedChequeStatus[]>
        {
            [IssuedChequeStatus.Draft] = [IssuedChequeStatus.Issued, IssuedChequeStatus.Cancelled],
            [IssuedChequeStatus.Issued] = [IssuedChequeStatus.Presented, IssuedChequeStatus.Cancelled],
            [IssuedChequeStatus.Presented] = [IssuedChequeStatus.Cleared, IssuedChequeStatus.Bounced],
            [IssuedChequeStatus.Cleared] = [],
            [IssuedChequeStatus.Bounced] = [],
            [IssuedChequeStatus.Cancelled] = [],
        };

    /// <summary>Whether <paramref name="to"/> is legal from <paramref name="from"/>.</summary>
    public static bool CanTransition(IssuedChequeStatus from, IssuedChequeStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);

    /// <summary>All targets legal from <paramref name="from"/>.</summary>
    public static IReadOnlyList<IssuedChequeStatus> AllowedTargets(IssuedChequeStatus from) =>
        Allowed.TryGetValue(from, out var next) ? next : [];

    /// <summary>Every ordered pair for test matrices.</summary>
    public static IEnumerable<(IssuedChequeStatus From, IssuedChequeStatus To)> AllPairs()
    {
        foreach (IssuedChequeStatus from in Enum.GetValues<IssuedChequeStatus>())
        foreach (IssuedChequeStatus to in Enum.GetValues<IssuedChequeStatus>())
            yield return (from, to);
    }
}