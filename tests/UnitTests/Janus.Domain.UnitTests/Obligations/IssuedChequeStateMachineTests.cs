using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class IssuedChequeStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        IssuedChequeStateMachine.AllPairs()
            .Select(p => new object[]
            {
                p.From,
                p.To,
                IssuedChequeStateMachine.CanTransition(p.From, p.To),
            });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_prompt_matrix(IssuedChequeStatus from, IssuedChequeStatus to, bool expected) =>
        Assert.Equal(expected, IssuedChequeStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[] { IssuedChequeStatus.Cleared, IssuedChequeStatus.Bounced, IssuedChequeStatus.Cancelled })
        {
            foreach (var target in IssuedChequeStateMachine.AllowedTargets(terminal))
                Assert.Fail($"{terminal} should be terminal but allows {target}");
        }
    }
}