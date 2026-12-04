using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ReceivablePromissoryNoteStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        ReceivablePromissoryNoteStateMachine.AllPairs()
            .Select(p => new object[]
            {
                p.From,
                p.To,
                ReceivablePromissoryNoteStateMachine.CanTransition(p.From, p.To),
            });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_matrix(ReceivablePromissoryNoteStatus from, ReceivablePromissoryNoteStatus to, bool expected) =>
        Assert.Equal(expected, ReceivablePromissoryNoteStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[] { ReceivablePromissoryNoteStatus.Collected, ReceivablePromissoryNoteStatus.Defaulted, ReceivablePromissoryNoteStatus.Returned })
        {
            foreach (var target in ReceivablePromissoryNoteStateMachine.AllowedTargets(terminal))
                Assert.Fail($"{terminal} should be terminal but allows {target}");
        }
    }
}