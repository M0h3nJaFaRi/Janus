using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Allowed receivable promissory-note transitions (OBL-04).</summary>
public static class ReceivablePromissoryNoteStateMachine
{
    private static readonly IReadOnlyDictionary<ReceivablePromissoryNoteStatus, ReceivablePromissoryNoteStatus[]> Allowed =
        new Dictionary<ReceivablePromissoryNoteStatus, ReceivablePromissoryNoteStatus[]>
        {
            [ReceivablePromissoryNoteStatus.Received] = [ReceivablePromissoryNoteStatus.Due, ReceivablePromissoryNoteStatus.Returned],
            [ReceivablePromissoryNoteStatus.Due] = [ReceivablePromissoryNoteStatus.Collected, ReceivablePromissoryNoteStatus.Defaulted],
            [ReceivablePromissoryNoteStatus.Collected] = [],
            [ReceivablePromissoryNoteStatus.Defaulted] = [],
            [ReceivablePromissoryNoteStatus.Returned] = [],
        };

    public static bool CanTransition(ReceivablePromissoryNoteStatus from, ReceivablePromissoryNoteStatus to) =>
        Allowed.TryGetValue(from, out var targets) && targets.Contains(to);

    public static IReadOnlyList<ReceivablePromissoryNoteStatus> AllowedTargets(ReceivablePromissoryNoteStatus from) =>
        Allowed.TryGetValue(from, out var targets) ? targets : [];

    public static IEnumerable<(ReceivablePromissoryNoteStatus From, ReceivablePromissoryNoteStatus To)> AllPairs()
    {
        foreach (ReceivablePromissoryNoteStatus from in Enum.GetValues<ReceivablePromissoryNoteStatus>())
        foreach (ReceivablePromissoryNoteStatus to in Enum.GetValues<ReceivablePromissoryNoteStatus>())
            yield return (from, to);
    }
}