using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed payable promissory-note transitions (OBL-04).</summary>
public static class PayablePromissoryNoteStateMachine
{
    private static readonly IReadOnlyDictionary<PayablePromissoryNoteStatus, PayablePromissoryNoteStatus[]> Allowed =
        new Dictionary<PayablePromissoryNoteStatus, PayablePromissoryNoteStatus[]>
        {
            [PayablePromissoryNoteStatus.Draft] = [PayablePromissoryNoteStatus.Issued, PayablePromissoryNoteStatus.Cancelled],
            [PayablePromissoryNoteStatus.Issued] = [PayablePromissoryNoteStatus.Due, PayablePromissoryNoteStatus.Cancelled],
            [PayablePromissoryNoteStatus.Due] = [PayablePromissoryNoteStatus.Settled, PayablePromissoryNoteStatus.Defaulted],
            [PayablePromissoryNoteStatus.Settled] = [],
            [PayablePromissoryNoteStatus.Defaulted] = [],
            [PayablePromissoryNoteStatus.Cancelled] = [],
        };

    public static bool CanTransition(PayablePromissoryNoteStatus from, PayablePromissoryNoteStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<PayablePromissoryNoteStatus> AllowedTargets(PayablePromissoryNoteStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : [];

    public static IEnumerable<(PayablePromissoryNoteStatus From, PayablePromissoryNoteStatus To)> AllPairs()
    {
        foreach (PayablePromissoryNoteStatus from in Enum.GetValues<PayablePromissoryNoteStatus>())
        foreach (PayablePromissoryNoteStatus to in Enum.GetValues<PayablePromissoryNoteStatus>())
            yield return (from, to);
    }
}