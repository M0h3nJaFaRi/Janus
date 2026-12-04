using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class SubscriptionStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        SubscriptionStateMachine.AllPairs()
            .Select(p => new object[] { p.From, p.To, SubscriptionStateMachine.CanTransition(p.From, p.To) });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_matrix(SubscriptionStatus from, SubscriptionStatus to, bool expected) =>
        Assert.Equal(expected, SubscriptionStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[] { SubscriptionStatus.Paid, SubscriptionStatus.Cancelled })
        {
            Assert.Empty(SubscriptionStateMachine.AllowedTargets(terminal));
        }
    }
}