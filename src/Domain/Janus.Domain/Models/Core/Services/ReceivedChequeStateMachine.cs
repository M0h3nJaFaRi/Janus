using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed received-cheque status transitions (M3 prompt / OBL-03).</summary>
public static class ReceivedChequeStateMachine
{
    private static readonly IReadOnlyDictionary<ReceivedChequeStatus, ReceivedChequeStatus[]> Allowed =
        new Dictionary<ReceivedChequeStatus, ReceivedChequeStatus[]>
        {
            [ReceivedChequeStatus.Received] =
            [
                ReceivedChequeStatus.Deposited,
                ReceivedChequeStatus.Endorsed,
                ReceivedChequeStatus.Returned,
            ],
            [ReceivedChequeStatus.Deposited] = [ReceivedChequeStatus.Cleared, ReceivedChequeStatus.Bounced],
            [ReceivedChequeStatus.Cleared] = [],
            [ReceivedChequeStatus.Bounced] = [],
            [ReceivedChequeStatus.Endorsed] = [],
            [ReceivedChequeStatus.Returned] = [],
        };

    /// <summary>Whether <paramref name="to"/> is legal from <paramref name="from"/>.</summary>
    public static bool CanTransition(ReceivedChequeStatus from, ReceivedChequeStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);

    /// <summary>All targets legal from <paramref name="from"/>.</summary>
    public static IReadOnlyList<ReceivedChequeStatus> AllowedTargets(ReceivedChequeStatus from) =>
        Allowed.TryGetValue(from, out var next) ? next : [];

    /// <summary>Every ordered pair for test matrices.</summary>
    public static IEnumerable<(ReceivedChequeStatus From, ReceivedChequeStatus To)> AllPairs()
    {
        foreach (ReceivedChequeStatus from in Enum.GetValues<ReceivedChequeStatus>())
        foreach (ReceivedChequeStatus to in Enum.GetValues<ReceivedChequeStatus>())
            yield return (from, to);
    }
}