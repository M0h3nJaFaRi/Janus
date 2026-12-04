using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ReceivedChequeStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        ReceivedChequeStateMachine.AllPairs()
            .Select(p => new object[]
            {
                p.From,
                p.To,
                ReceivedChequeStateMachine.CanTransition(p.From, p.To),
            });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_prompt_matrix(ReceivedChequeStatus from, ReceivedChequeStatus to, bool expected) =>
        Assert.Equal(expected, ReceivedChequeStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[]
                 {
                     ReceivedChequeStatus.Cleared,
                     ReceivedChequeStatus.Bounced,
                     ReceivedChequeStatus.Endorsed,
                     ReceivedChequeStatus.Returned,
                 })
        {
            foreach (var target in ReceivedChequeStateMachine.AllowedTargets(terminal))
                Assert.Fail($"{terminal} should be terminal but allows {target}");
        }
    }
}