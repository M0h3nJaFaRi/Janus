using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class BankGuaranteeStateMachineTests
{
    public static IEnumerable<object[]> TransitionMatrix() =>
        BankGuaranteeStateMachine.AllPairs()
            .Select(p => new object[]
            {
                p.From,
                p.To,
                BankGuaranteeStateMachine.CanTransition(p.From, p.To),
            });

    [Theory]
    [MemberData(nameof(TransitionMatrix))]
    public void CanTransition_matches_matrix(BankGuaranteeStatus from, BankGuaranteeStatus to, bool expected) =>
        Assert.Equal(expected, BankGuaranteeStateMachine.CanTransition(from, to));

    [Fact]
    public void Terminal_states_have_no_outbound_transitions()
    {
        foreach (var terminal in new[] { BankGuaranteeStatus.Expired, BankGuaranteeStatus.Released })
        {
            foreach (var target in BankGuaranteeStateMachine.AllowedTargets(terminal))
                Assert.Fail($"{terminal} should be terminal but allows {target}");
        }
    }
}