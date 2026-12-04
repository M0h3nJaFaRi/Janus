using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class InsurancePolicyStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        InsurancePolicyStateMachine.AllPairs()
            .Select(p => new object[] { p.From, p.To, InsurancePolicyStateMachine.CanTransition(p.From, p.To) });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_matrix(InsurancePolicyStatus from, InsurancePolicyStatus to, bool expected) =>
        Assert.Equal(expected, InsurancePolicyStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[]
                 {
                     InsurancePolicyStatus.Paid,
                     InsurancePolicyStatus.Lapsed,
                     InsurancePolicyStatus.Expired,
                     InsurancePolicyStatus.Cancelled,
                 })
        {
            Assert.Empty(InsurancePolicyStateMachine.AllowedTargets(terminal));
        }
    }
}