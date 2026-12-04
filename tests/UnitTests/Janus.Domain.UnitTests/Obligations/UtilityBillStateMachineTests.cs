using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class UtilityBillStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        UtilityBillStateMachine.AllPairs()
            .Select(p => new object[] { p.From, p.To, UtilityBillStateMachine.CanTransition(p.From, p.To) });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_matrix(UtilityBillStatus from, UtilityBillStatus to, bool expected) =>
        Assert.Equal(expected, UtilityBillStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[] { UtilityBillStatus.Paid, UtilityBillStatus.Cancelled })
        {
            Assert.Empty(UtilityBillStateMachine.AllowedTargets(terminal));
        }
    }
}