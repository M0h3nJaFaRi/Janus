using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class PayablePromissoryNoteStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        PayablePromissoryNoteStateMachine.AllPairs()
            .Select(p => new object[]
            {
                p.From,
                p.To,
                PayablePromissoryNoteStateMachine.CanTransition(p.From, p.To),
            });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_matrix(PayablePromissoryNoteStatus from, PayablePromissoryNoteStatus to, bool expected) =>
        Assert.Equal(expected, PayablePromissoryNoteStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[] { PayablePromissoryNoteStatus.Settled, PayablePromissoryNoteStatus.Defaulted, PayablePromissoryNoteStatus.Cancelled })
        {
            foreach (var target in PayablePromissoryNoteStateMachine.AllowedTargets(terminal))
                Assert.Fail($"{terminal} should be terminal but allows {target}");
        }
    }
}